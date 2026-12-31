namespace HoshiBot.Domain.Entities;

// Which audiences a guild serves. Decides what the Setup Wizard and the navigation offer, and
// whether a feature runs: a feature switched on under an audience the guild has off counts as off
// (HoshiBotDbContext.ActiveGuildFeatures). A guild can be any combination (e.g. an alliance that
// also tracks a whole server), so this is a flags enum, not a mutually-exclusive choice. None
// means no audience is on, so only guild-wide features run.
[Flags]
public enum GuildAudience
{
    None = 0,
    Alliance = 1,
    Server = 2,
    Community = 4,
    VeilGroup = 8,

    // Guild-wide features that apply to the whole Discord regardless of which audience(s) a
    // guild serves (e.g. Ops Level Roles, Rank Roles, Player Assignment). Unlike the four
    // audiences above, Guild is NOT a guild-selectable audience — it's never written to
    // GuildSettings.Audiences and never appears in the audience picker; the Features page
    // always shows its section. Guild-scoped (GuildAllianceId == null), like Server/VeilGroup/
    // Community.
    Guild = 16,
}
