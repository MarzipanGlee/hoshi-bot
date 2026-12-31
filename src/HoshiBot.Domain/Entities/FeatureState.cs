namespace HoshiBot.Domain.Entities;

// Everything that decides whether one feature runs for one scope (audience, or one alliance). Ask
// IsActive; the parts are there for the admin pages, which show the real switch position and why a
// switched-on feature still doesn't run.
//
// Deliberately not here: "configured" and "its dependencies are on". Those differ per feature and
// describe a setup that is incomplete, not one that is off (see IFeatureModule).
//
// The same rule exists as SQL in HoshiBotDbContext.ActiveGuildFeatures, for queries across many
// features or guilds. A condition added here belongs there too.
public readonly record struct FeatureState(bool SwitchedOn, bool AudienceOn)
{
    public bool IsActive => SwitchedOn && AudienceOn;

    // served is GuildSettings.Audiences. Guild-wide features belong to no selectable audience, so
    // nothing can switch theirs off.
    public static FeatureState For(bool switchedOn, GuildAudience audience, GuildAudience served) =>
        new(switchedOn, audience == GuildAudience.Guild || (served & audience) != GuildAudience.None);
}
