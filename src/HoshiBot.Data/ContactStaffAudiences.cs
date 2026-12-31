using HoshiBot.Domain.Entities;

namespace HoshiBot.Data;

// Which audiences get a "contact senior staff" button on an alliance's Command Bridge. The single
// source of truth for that rule, shared by the hub builder (HoshiBot.Discord) and the admin overview
// (HoshiBot.Web), so the overview can't claim a button the hub doesn't post.
public class ContactStaffAudiences(GuildFeatureService featureService, GuildFeatureSettingsService settingsService)
{
    // An audience counts when Tickets or AnonymousMessaging is enabled for it AND that same feature
    // has a channel set. Enabled alone is not enough: with no channel there is nowhere to deliver the
    // message. The Alliance audience means this one alliance, never a sibling.
    public async Task<List<GuildAudience>> GetConfiguredAsync(ulong guildId, int guildAllianceId)
    {
        var relevant = GuildFeatureAudiences.RelevantAudiences(GuildFeature.Tickets); // same set as AnonymousMessaging
        var configured = new List<GuildAudience>();

        foreach (var audience in GuildFeatureAudiences.EnumerateFlags(relevant))
        {
            var allianceId = audience == GuildAudience.Alliance ? guildAllianceId : (int?)null;

            if (await IsReadyAsync(guildId, GuildFeature.Tickets, audience, allianceId, TicketsSettingKeys.Channel)
                || await IsReadyAsync(guildId, GuildFeature.AnonymousMessaging, audience, allianceId, AnonymousMessagingSettingKeys.Channel))
                configured.Add(audience);
        }

        return configured;
    }

    private async Task<bool> IsReadyAsync(ulong guildId, GuildFeature feature, GuildAudience audience, int? allianceId, string channelKey) =>
        await featureService.IsEnabledAsync(guildId, feature, audience, allianceId)
        && await settingsService.GetSnowflakeAsync(guildId, feature, audience, allianceId, channelKey) is not null;
}
