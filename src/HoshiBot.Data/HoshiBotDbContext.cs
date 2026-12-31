using HoshiBot.Domain;
using HoshiBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HoshiBot.Data;

public class HoshiBotDbContext(DbContextOptions<HoshiBotDbContext> options) : DbContext(options)
{
    public DbSet<DiscordGuild> DiscordGuilds => Set<DiscordGuild>();

    public DbSet<StfcRegion> StfcRegions => Set<StfcRegion>();

    public DbSet<StfcVeilGroup> StfcVeilGroups => Set<StfcVeilGroup>();

    public DbSet<StfcServer> StfcServers => Set<StfcServer>();

    public DbSet<StfcServerDiscordInvite> StfcServerDiscordInvites => Set<StfcServerDiscordInvite>();

    public DbSet<StfcVeilGroupDiscordInvite> StfcVeilGroupDiscordInvites => Set<StfcVeilGroupDiscordInvite>();

    public DbSet<StfcAlliance> StfcAlliances => Set<StfcAlliance>();

    public DbSet<StfcAllianceDiscordInvite> StfcAllianceDiscordInvites => Set<StfcAllianceDiscordInvite>();

    public DbSet<StfcAllianceNameHistory> StfcAllianceNameHistories => Set<StfcAllianceNameHistory>();

    public DbSet<StfcPlayer> StfcPlayers => Set<StfcPlayer>();

    public DbSet<StfcPlayerNameHistory> StfcPlayerNameHistories => Set<StfcPlayerNameHistory>();

    public DbSet<StfcSystem> StfcSystems => Set<StfcSystem>();

    public DbSet<StfcTerritory> StfcTerritories => Set<StfcTerritory>();

    public DbSet<StfcTerritorySchedule> StfcTerritorySchedules => Set<StfcTerritorySchedule>();

    public DbSet<StfcTerritoryOwnership> StfcTerritoryOwnerships => Set<StfcTerritoryOwnership>();

    public DbSet<StfcTerritoryNeighbour> StfcTerritoryNeighbours => Set<StfcTerritoryNeighbour>();

    public DbSet<StfcTerritoryService> StfcTerritoryServices => Set<StfcTerritoryService>();

    public DbSet<StfcTerritoryServiceSlot> StfcTerritoryServiceSlots => Set<StfcTerritoryServiceSlot>();

    public DbSet<TerritoryServiceSyncState> TerritoryServiceSyncStates => Set<TerritoryServiceSyncState>();

    public DbSet<TerritoryServiceSelection> TerritoryServiceSelections => Set<TerritoryServiceSelection>();

    public DbSet<ConditionalRoleRule> ConditionalRoleRules => Set<ConditionalRoleRule>();

    public DbSet<ConditionalRoleCondition> ConditionalRoleConditions => Set<ConditionalRoleCondition>();

    public DbSet<ConditionalRoleNode> ConditionalRoleNodes => Set<ConditionalRoleNode>();

    public DbSet<TerritoryCaptureSentMessage> TerritoryCaptureSentMessages => Set<TerritoryCaptureSentMessage>();

    public DbSet<StfcAllianceDiplomacy> StfcAllianceDiplomacies => Set<StfcAllianceDiplomacy>();

    public DbSet<DiscordUser> DiscordUsers => Set<DiscordUser>();

    public DbSet<UserPlayer> UserPlayers => Set<UserPlayer>();

    public DbSet<GuildMember> GuildMembers => Set<GuildMember>();

    public DbSet<GuildAlliance> GuildAlliances => Set<GuildAlliance>();

    public DbSet<GuildServer> GuildServers => Set<GuildServer>();

    public DbSet<GuildVeilGroup> GuildVeilGroups => Set<GuildVeilGroup>();

    public DbSet<GuildAdminRole> GuildAdminRoles => Set<GuildAdminRole>();

    public DbSet<GuildSettings> GuildSettings => Set<GuildSettings>();

    public DbSet<GuildAlertChannel> GuildAlertChannels => Set<GuildAlertChannel>();

    public DbSet<GuildAudienceSettings> GuildAudienceSettings => Set<GuildAudienceSettings>();

    public DbSet<GlobalAdmin> GlobalAdmins => Set<GlobalAdmin>();

    public DbSet<Absence> Absences => Set<Absence>();

    public DbSet<ThreadRemovalRequest> ThreadRemovalRequests => Set<ThreadRemovalRequest>();

    public DbSet<CommandBridgeRepublishRequest> CommandBridgeRepublishRequests => Set<CommandBridgeRepublishRequest>();

    // Who the bot has boarded, and the Publish/Backfill jobs the Web admin queued for it.
    public DbSet<BoardingEntry> BoardingEntries => Set<BoardingEntry>();

    public DbSet<BoardingRequest> BoardingRequests => Set<BoardingRequest>();

    public DbSet<Alert> Alerts => Set<Alert>();

    public DbSet<AlertNotification> AlertNotifications => Set<AlertNotification>();

    public DbSet<ShieldReminder> ShieldReminders => Set<ShieldReminder>();

    public DbSet<ShieldReminderNotification> ShieldReminderNotifications => Set<ShieldReminderNotification>();

    public DbSet<Announcement> Announcements => Set<Announcement>();

    // Read tracking is kind-agnostic: any feature that posts something members should confirm
    // registers a ReadablePost, and the receipts hang off that rather than off Announcement.
    public DbSet<ReadablePost> ReadablePosts => Set<ReadablePost>();

    public DbSet<ReadReceipt> ReadReceipts => Set<ReadReceipt>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<RoeViolationReport> RoeViolationReports => Set<RoeViolationReport>();

    public DbSet<PendingModalInput> PendingModalInputs => Set<PendingModalInput>();

    // The raw switches, including those of audiences the guild has switched off. Only for code that
    // edits the rows; anything asking "is this feature on?" reads ActiveGuildFeatures.
    public DbSet<GuildEnabledFeature> GuildEnabledFeatures => Set<GuildEnabledFeature>();

    // The features that are really on: switched on AND under an audience the guild serves
    // (GuildSettings.Audiences). Switching an audience off keeps its rows, so switching it back on
    // restores the setup. Guild-wide features belong to no selectable audience and always count.
    // The SQL form of FeatureState.IsActive; the two must agree.
    public IQueryable<GuildEnabledFeature> ActiveGuildFeatures => GuildEnabledFeatures.Where(f =>
        f.Audience == GuildAudience.Guild
        || GuildSettings.Any(s => s.GuildId == f.GuildId && (s.Audiences & f.Audience) != GuildAudience.None));

    public DbSet<GuildFeatureSettingSnowflake> GuildFeatureSettingSnowflakes => Set<GuildFeatureSettingSnowflake>();

    public DbSet<GuildFeatureSettingText> GuildFeatureSettingTexts => Set<GuildFeatureSettingText>();

    public DbSet<GuildFeatureChannel> GuildFeatureChannels => Set<GuildFeatureChannel>();

    public DbSet<AiChatIndexedMessage> AiChatIndexedMessages => Set<AiChatIndexedMessage>();

    public DbSet<AiChatBackfillState> AiChatBackfillStates => Set<AiChatBackfillState>();

    public DbSet<MemberInterview> MemberInterviews => Set<MemberInterview>();

    public DbSet<MemberInterviewMessage> MemberInterviewMessages => Set<MemberInterviewMessage>();

    public DbSet<GuildMemberNote> GuildMemberNotes => Set<GuildMemberNote>();

    public DbSet<MemberNoteSuggestion> MemberNoteSuggestions => Set<MemberNoteSuggestion>();

    public DbSet<GuildMemory> GuildMemories => Set<GuildMemory>();

    public DbSet<AiChatProviderHealth> AiChatProviderHealths => Set<AiChatProviderHealth>();

    public DbSet<ForwardedAnnouncement> ForwardedAnnouncements => Set<ForwardedAnnouncement>();

    public DbSet<PlayerLinkReview> PlayerLinkReviews => Set<PlayerLinkReview>();

    public DbSet<ChannelPermissionExpectation> ChannelPermissionExpectations => Set<ChannelPermissionExpectation>();

    public DbSet<StfcServerStatus> StfcServerStatuses => Set<StfcServerStatus>();

    public DbSet<StfcEventStatus> StfcEventStatuses => Set<StfcEventStatus>();

    public DbSet<StfcNewsPost> StfcNewsPosts => Set<StfcNewsPost>();

    public DbSet<StfcNewsPostGuildMessage> StfcNewsPostGuildMessages => Set<StfcNewsPostGuildMessage>();

    public DbSet<StfcEventDateConfirmation> StfcEventDateConfirmations => Set<StfcEventDateConfirmation>();

    public DbSet<TrustedUser> TrustedUsers => Set<TrustedUser>();

    public DbSet<StfcNewsSettings> StfcNewsSettings => Set<StfcNewsSettings>();

    public DbSet<IncursionsRegionDefault> IncursionsRegionDefaults => Set<IncursionsRegionDefault>();

    public DbSet<StfcClientRelease> StfcClientReleases => Set<StfcClientRelease>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // pgvector: registers the `vector` extension so the AiChatIndexedMessage.Embedding column
        // (type vector(768)) and its distance operators are available (see AiChatEmbeddingService /
        // AiChatIndexService hybrid search). Requires a pgvector-capable Postgres image.
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HoshiBotDbContext).Assembly);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        RefreshSearchKeys();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        RefreshSearchKeys();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    // Keeps StfcPlayer.NameKey / StfcAlliance.NameKey+TagKey in step with the names they derive from.
    //
    // Done here rather than at each write site because there are ten of those — the two import
    // services, the seeder, /link-player's ghost row, the STFC admin Create/Edit pages (which
    // Attach+Modified a detached entity, so they cannot recompute anything themselves) — and a key
    // that silently goes stale is worse than one that never existed: the row simply stops being
    // findable, with nothing to notice.
    //
    // Empty maps to null on purpose: a name with nothing typeable in it (キャプテンネモ) has no key,
    // and "" would match every substring search and make all such rows match one another.
    private void RefreshSearchKeys()
    {
        foreach (var entry in ChangeTracker.Entries<StfcPlayer>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Entity.NameKey = KeyOrNull(entry.Entity.Name);
        }

        foreach (var entry in ChangeTracker.Entries<StfcAlliance>())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified))
                continue;

            entry.Entity.NameKey = KeyOrNull(entry.Entity.Name);
            entry.Entity.TagKey = KeyOrNull(entry.Entity.Tag);
        }
    }

    private static string? KeyOrNull(string? source) =>
        string.IsNullOrEmpty(source) ? null : PlayerNameKey.Compute(source) is { Length: > 0 } key ? key : null;
}
