using Iom.Core;

namespace Iom.Tests;

public class OverviewTests
{
    [Fact]
    public void StarterRecommendationsUseDefaultRatesAndTies()
    {
        var overview = new FarmingOverview(new FarmingProfile(new PlayerSettings()));
        var ore = overview.Ore(1, false);
        var vein = overview.Vein(1, false, null, null);
        Assert.Equal("Floor 1", ore.FloorLabel);
        Assert.Equal(23040, ore.Rate);
        Assert.Equal("Floors 1–8", vein.FloorLabel);
        Assert.Equal(192, vein.Rate);
        Assert.False(ore.Drone);
        Assert.False(vein.Drone);
    }

    [Fact]
    public void ImportedSummariesTrackBothCalculatorsWithTemporaryModifiers()
    {
        var settings = new PlayerSettings
        {
            Imported = StatsImport.Parse("""
                {"worlds_unlocked":4,"current_floor":89,"game_speed_multi":1.05,
                 "void_portal_chance":50,"void_portal_multi":4,"vein_researched_array":21,
                 "golden_vein_multi":2,"ores_per_screen":12}
                """),
            UseImport = true
        };
        var profile = new FarmingProfile(settings);
        var overview = new FarmingOverview(profile);
        foreach (var include in new[] { false, true })
        {
            var ore = overview.Ore(47, include);
            var expectedOre = new OreCalculator(profile).Calculate(47, include);
            var topOre = expectedOre.Ranking[0];
            Assert.Equal(topOre.Floor.ToString(), ore.Floors);
            Assert.Equal(expectedOre.UseDrone, ore.Drone);
            Assert.Equal(topOre.Rate(ore.Drone), ore.Rate);

            var vein = overview.Vein(14, include, 0.1, 0.5);
            var expectedVein = new VeinCalculator(profile).Calculate(14, include, 0.1, 0.5);
            Assert.Equal(expectedVein.Ranking[0].Label, vein.Floors);
            Assert.Equal(expectedVein.UseDrone, vein.Drone);
            Assert.Equal(expectedVein.Ranking[0].Rate, vein.Rate);
        }
    }

    [Fact]
    public void UnavailableResultsHaveAnExplanationInsteadOfAWinningFloor()
    {
        var data = new PlayerSettings();
        data.Manual["ores_per_screen"] = "0";
        var overview = new FarmingOverview(new FarmingProfile(data));
        foreach (var summary in new[] { overview.Ore(1, false), overview.Vein(1, false, null, null),
                     overview.Vein(17, false, null, null) })
        {
            Assert.Null(summary.Floors);
            Assert.NotNull(summary.Message);
        }
    }

    [Fact]
    public void OutOfRangeOreRateDoesNotBreakVeins()
    {
        var data = new PlayerSettings();
        data.Manual["ore_income_multi"] = "1e308";
        var overview = new FarmingOverview(new FarmingProfile(data));
        Assert.Null(overview.Ore(1, false).Floors);
        Assert.Equal(192, overview.Vein(1, false, null, null).Rate);
    }

    [Fact]
    public void RawExportAndIgnoredFieldsAreAbsentFromSavedSettings()
    {
        var data = new PlayerSettings
        {
            Imported = StatsImport.Parse("""
                {"current_floor":14,"unknown":"ignored-test-marker","nested":{"notes":"unused-text"}}
                """),
            UseImport = true
        };
        var encoded = data.Encode();
        Assert.DoesNotContain("ignored-test-marker", encoded);
        Assert.DoesNotContain("unused-text", encoded);
        Assert.Equal("14", PlayerSettings.Restore(encoded).Active["current_floor"]);
    }
}
