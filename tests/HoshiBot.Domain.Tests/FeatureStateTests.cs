using System.Runtime.CompilerServices;
using HoshiBot.Domain.Entities;

namespace HoshiBot.Domain.Tests;

public class FeatureStateTests
{
    [Theory]
    [InlineData(true, GuildAudience.Community, GuildAudience.Community, true)]
    [InlineData(true, GuildAudience.Community, GuildAudience.Alliance | GuildAudience.Community, true)]
    [InlineData(true, GuildAudience.Community, GuildAudience.Alliance, false)]
    [InlineData(true, GuildAudience.Alliance, GuildAudience.None, false)]
    [InlineData(false, GuildAudience.Community, GuildAudience.Community, false)]
    [InlineData(true, GuildAudience.Guild, GuildAudience.None, true)]
    [InlineData(false, GuildAudience.Guild, GuildAudience.Alliance, false)]
    public void Active_needs_the_switch_and_the_audience(bool switchedOn, GuildAudience audience, GuildAudience served, bool active) =>
        Assert.Equal(active, FeatureState.For(switchedOn, audience, served).IsActive);

    [Fact]
    public void A_switched_off_audience_keeps_the_switch_position()
    {
        var state = FeatureState.For(switchedOn: true, GuildAudience.Community, served: GuildAudience.Alliance);

        Assert.True(state.SwitchedOn);
        Assert.False(state.AudienceOn);
    }

    // The raw table ignores the audience, so reading it to ask "is this on?" is a bug that compiles.
    // Only the code that edits the rows, or that builds a FeatureState from them, may name it.
    private static readonly string[] RawTableFiles =
    [
        "FeatureSettingsSnapshot.cs",
        "GuildAllianceService.cs",
        "GuildFeatureService.cs",
        "HoshiBotDbContext.cs",
        "SeedExtensions.cs",
    ];

    [Fact]
    public void Only_known_files_read_the_raw_feature_switches()
    {
        var src = Path.Combine(TestDirectory(), "..", "..", "src");
        var separator = Path.DirectorySeparatorChar;
        var offenders = new[] { "*.cs", "*.razor" }
            .SelectMany(p => Directory.EnumerateFiles(src, p, SearchOption.AllDirectories))
            .Where(f => !f.Contains($"{separator}obj{separator}") && !f.Contains($"{separator}bin{separator}")
                && !f.Contains($"{separator}Migrations{separator}"))
            .Where(f => File.ReadAllText(f).Contains(".GuildEnabledFeatures"))
            .Select(f => Path.GetFileName(f))
            .Except(RawTableFiles)
            .ToList();

        Assert.True(offenders.Count == 0,
            $"Use GuildFeatureService or HoshiBotDbContext.ActiveGuildFeatures instead of GuildEnabledFeatures in: {string.Join(", ", offenders)}");
    }

    private static string TestDirectory([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
}
