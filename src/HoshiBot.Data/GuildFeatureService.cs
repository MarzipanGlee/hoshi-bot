using HoshiBot.Domain.Entities;
using HoshiBot.Domain.Localization;
using Microsoft.EntityFrameworkCore;

namespace HoshiBot.Data;

// Presence of a GuildEnabledFeature row means "on" for that guild+audience — absence means
// disabled (the default). A row under an audience the guild has switched off counts as disabled too:
// GetStateAsync answers for one scope (FeatureState), the list reads below go through
// HoshiBotDbContext.ActiveGuildFeatures. Used both to gate feature
// entry points and to filter which Command Bridge hub buttons get posted for a guild.
//
// Single-audience features (7 of 14) have only one possible Audience value
// (GuildFeatureAudiences.SingleAudience) — the guild-wide overloads below are exactly
// equivalent to the audience-explicit ones for those. For the 7 multi-audience features
// (Announcements/Tickets/AnonymousMessaging/ServerStatus/InfiniteIncursions/RankRoles/OpsLevelRoles),
// the guild-wide overloads are a transitional shim ("enabled if ANY relevant audience is on" / "set every
// relevant audience at once") preserving today's one-shared-switch behavior for call sites
// that haven't yet been upgraded to call the audience-explicit overloads directly — see the
// per-audience settings plan's phased build sequence.
public class GuildFeatureService(IDbContextFactory<HoshiBotDbContext> dbFactory)
{
    // The current state of one feature in one exact scope: whether it runs, and if not, why.
    public async Task<FeatureState> GetStateAsync(ulong guildId, GuildFeature feature, GuildAudience audience, int? guildAllianceId)
    {
        FeatureScopeGuard.Validate(audience, guildAllianceId);
        await using var db = await dbFactory.CreateDbContextAsync();
        // From DiscordGuilds, so a guild without a settings row still gets an answer in one query.
        var row = await db.DiscordGuilds
            .Where(g => g.Id == guildId)
            .Select(g => new
            {
                SwitchedOn = db.GuildEnabledFeatures.Any(f =>
                    f.GuildId == guildId && f.Feature == feature && f.Audience == audience && f.GuildAllianceId == guildAllianceId),
                Served = db.GuildSettings.Where(s => s.GuildId == guildId).Select(s => (GuildAudience?)s.Audiences).FirstOrDefault(),
            })
            .FirstOrDefaultAsync();
        return FeatureState.For(row?.SwitchedOn ?? false, audience, row?.Served ?? GuildAudience.None);
    }

    public async Task<bool> IsEnabledAsync(ulong guildId, GuildFeature feature, GuildAudience audience, int? guildAllianceId) =>
        (await GetStateAsync(guildId, feature, audience, guildAllianceId)).IsActive;

    // True when at least one of these features is on for this EXACT scope — "does anything here
    // actually read that setting?", which is what decides whether a shared-setting card is worth
    // showing (see SharedSettingUsage).
    //
    // Features that cannot apply to this audience at all are dropped first rather than queried: a
    // guild-wide feature reads the audience settings' copy of a role, never an alliance's, so its
    // being enabled says nothing about whether THIS alliance's card matters. An empty list after
    // that filter is a definite no, and skips the query entirely.
    public async Task<bool> AnyEnabledAsync(ulong guildId, IReadOnlyList<GuildFeature> features, GuildAudience audience, int? guildAllianceId)
    {
        FeatureScopeGuard.Validate(audience, guildAllianceId);

        var applicable = features.Where(f => GuildFeatureAudiences.RelevantAudiences(f).HasFlag(audience)).ToList();
        if (applicable.Count == 0)
            return false;

        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.ActiveGuildFeatures.AnyAsync(f =>
            f.GuildId == guildId && applicable.Contains(f.Feature) && f.Audience == audience && f.GuildAllianceId == guildAllianceId);
    }

    public async Task<bool> IsEnabledAsync(ulong guildId, GuildFeature feature)
    {
        var relevant = GuildFeatureAudiences.RelevantAudiences(feature);
        var enabled = await GetEnabledAudiencesAsync(guildId, feature);
        return GuildFeatureAudiences.EnumerateFlags(relevant).Any(enabled.Contains);
    }

    // Gate helper for interaction handlers: null when the feature is enabled for this guild, else the
    // localized "disabled" message to return. Collapses the repeated
    // `if (!await IsEnabledAsync(id, X)) return DisabledMessage(X, lang)` guard — and its duplicated
    // feature arg — to `if (await EnsureEnabledAsync(id, X, lang) is { } msg) return <wrap>(msg)`.
    public async Task<string?> EnsureEnabledAsync(ulong guildId, GuildFeature feature, Language lang) =>
        await IsEnabledAsync(guildId, feature) ? null : DisabledMessage(feature, lang);

    // The distinct guilds that have this feature enabled for any audience/alliance — the guild set a
    // feature's periodic job iterates. Replaces the verbatim
    // `db.GuildEnabledFeatures.Where(f => f.Feature == X).Select(f => f.GuildId).Distinct()` that was
    // copy-pasted across ~11 sync/notify jobs.
    public async Task<List<ulong>> GetEnabledGuildIdsAsync(GuildFeature feature, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.ActiveGuildFeatures
            .Where(f => f.Feature == feature)
            .Select(f => f.GuildId)
            .Distinct()
            .ToListAsync(ct);
    }

    // Distinct audiences enabled for this feature (across all alliances for the Alliance
    // audience). Alliance identity is not distinguished here — use GetEnabledAllianceIdsAsync
    // for that; this answers "is the feature on for any scope of this audience?".
    public async Task<HashSet<GuildAudience>> GetEnabledAudiencesAsync(ulong guildId, GuildFeature feature)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return (await db.ActiveGuildFeatures
            .Where(f => f.GuildId == guildId && f.Feature == feature)
            .Select(f => f.Audience)
            .ToListAsync())
            .ToHashSet();
    }

    // The specific linked alliances this feature is enabled for (Audience == Alliance rows).
    public async Task<HashSet<int>> GetEnabledAllianceIdsAsync(ulong guildId, GuildFeature feature)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return (await db.ActiveGuildFeatures
            .Where(f => f.GuildId == guildId && f.Feature == feature && f.Audience == GuildAudience.Alliance && f.GuildAllianceId != null)
            .Select(f => f.GuildAllianceId!.Value)
            .ToListAsync())
            .ToHashSet();
    }

    // Bulk fetch of every enabled (Feature, Audience, GuildAllianceId) tuple for a guild — lets
    // the nav menu and Features page load all enablement in one round-trip instead of a query
    // per feature.
    public async Task<HashSet<(GuildFeature Feature, GuildAudience Audience, int? GuildAllianceId)>> GetEnabledAsync(ulong guildId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return (await db.ActiveGuildFeatures
            .Where(f => f.GuildId == guildId)
            .Select(f => new { f.Feature, f.Audience, f.GuildAllianceId })
            .ToListAsync())
            .Select(f => (f.Feature, f.Audience, f.GuildAllianceId))
            .ToHashSet();
    }

    // Guild-wide bulk fetch — which of the 12 GuildFeature values are OFF for this guild
    // (i.e. not enabled for any of their relevant audiences). Transitional shim for
    // call sites not yet upgraded to be audience-aware (e.g. CommandBridge hub filtering
    // before its own phased pass); mirrors the old GuildDisabledFeature-backed method this
    // replaces.
    public async Task<HashSet<GuildFeature>> GetDisabledAsync(ulong guildId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var enabledByFeature = (await db.ActiveGuildFeatures
            .Where(f => f.GuildId == guildId)
            .Select(f => new { f.Feature, f.Audience })
            .ToListAsync())
            .GroupBy(f => f.Feature)
            .ToDictionary(g => g.Key, g => g.Select(f => f.Audience).ToHashSet());

        var disabled = new HashSet<GuildFeature>();
        foreach (var feature in Enum.GetValues<GuildFeature>())
        {
            var relevant = GuildFeatureAudiences.RelevantAudiences(feature);
            var enabledAudiences = enabledByFeature.GetValueOrDefault(feature, []);
            if (!GuildFeatureAudiences.EnumerateFlags(relevant).Any(enabledAudiences.Contains))
                disabled.Add(feature);
        }

        return disabled;
    }

    // Switches one audience on or off for the guild. Its feature rows are kept either way; while the
    // audience is off they count as disabled (HoshiBotDbContext.ActiveGuildFeatures).
    //
    // Switching on restamps EnabledAt, for the reason that field gives: turning it back on means start
    // again. Without it, Boarding would DM everyone who joined while the audience was off. Stamped
    // before the audience becomes active, so no job can see the old date.
    public async Task<GuildAudience> SetAudienceAsync(ulong guildId, GuildAudience audience, bool enabled)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var settings = await db.GuildSettings.FirstOrDefaultAsync(s => s.GuildId == guildId);
        if (settings is null)
        {
            settings = new GuildSettings { GuildId = guildId };
            db.GuildSettings.Add(settings);
        }

        if (enabled && !settings.Audiences.HasFlag(audience))
        {
            var now = DateTimeOffset.UtcNow;
            await db.GuildEnabledFeatures
                .Where(f => f.GuildId == guildId && f.Audience == audience)
                .ExecuteUpdateAsync(u => u.SetProperty(f => f.EnabledAt, now));
        }

        settings.Audiences = enabled ? settings.Audiences | audience : settings.Audiences & ~audience;
        await db.SaveChangesAsync();
        return settings.Audiences;
    }

    public async Task SetEnabledAsync(ulong guildId, GuildFeature feature, GuildAudience audience, int? guildAllianceId, bool enabled)
    {
        FeatureScopeGuard.Validate(audience, guildAllianceId);
        await using var db = await dbFactory.CreateDbContextAsync();
        var existing = await db.GuildEnabledFeatures.FirstOrDefaultAsync(f =>
            f.GuildId == guildId && f.Feature == feature && f.Audience == audience && f.GuildAllianceId == guildAllianceId);

        if (enabled)
        {
            if (existing is null)
            {
                // EnabledAt is stamped here and only here — see the field's comment for why it does
                // not live in a feature's settings.
                db.GuildEnabledFeatures.Add(new GuildEnabledFeature
                {
                    GuildId = guildId,
                    Feature = feature,
                    Audience = audience,
                    GuildAllianceId = guildAllianceId,
                    EnabledAt = DateTimeOffset.UtcNow,
                });
            }
        }
        else if (existing is not null)
        {
            db.GuildEnabledFeatures.Remove(existing);
        }

        await db.SaveChangesAsync();
    }

    // Guild-wide shim: set the feature on/off across every relevant audience at once. For the
    // Alliance audience this fans out to every linked alliance (each needs its own row); other
    // audiences are guild-scoped (null). Used by the setup wizard / bulk-toggle paths that
    // don't target a single alliance.
    public async Task SetEnabledAsync(ulong guildId, GuildFeature feature, bool enabled)
    {
        var relevant = GuildFeatureAudiences.RelevantAudiences(feature);
        foreach (var audience in GuildFeatureAudiences.EnumerateFlags(relevant))
        {
            if (audience == GuildAudience.Alliance)
            {
                await using var db = await dbFactory.CreateDbContextAsync();
                var allianceIds = await db.GuildAlliances
                    .Where(ga => ga.GuildId == guildId)
                    .Select(ga => ga.Id)
                    .ToListAsync();
                foreach (var allianceId in allianceIds)
                    await SetEnabledAsync(guildId, feature, audience, allianceId, enabled);
            }
            else
            {
                await SetEnabledAsync(guildId, feature, audience, null, enabled);
            }
        }
    }

    // Label/message texts live in the message catalog ("Feature.<X>" / "Audience.<X>" /
    // "Feature.Disabled" keys); these delegations keep the historical call-site shape.
    public static string DisabledMessage(GuildFeature feature, Language lang) =>
        Msg.Feature.Disabled(lang, feature);

    public static string AudienceLabel(GuildAudience audience, Language lang) =>
        Msg.Audience.Label(lang, audience);

    public static string FeatureLabel(GuildFeature feature, Language lang) =>
        Msg.Feature.Label(lang, feature);
}
