using Iom.Core;

namespace Iom.Tests;

public class FishingTests
{
    [Fact]
    public void StarterMatchesObefishRowsThreeThroughFive()
    {
        var result = new Fishing(Stats.Defaults());
        Assert.Equal(18, result.Missing);
        Assert.Equal(3, result.Options.Length);
        var rod = Assert.IsType<FishingUpgrade>(result.Best);
        Assert.Equal("Fishing Rod", rod.Name);
        Assert.Equal(10, rod.Cost);
        Assert.Equal(.2, rod.Growth, 8);
        Assert.Equal(.024, rod.PerHour, 8);
        Assert.Equal("8h 20m 00s", rod.Duration);
        Assert.Equal(175.3585792, rod.Score * 100000, 6);
        Assert.Equal(17, result.Options[1].Hours, 8);
        Assert.Equal(.3, result.Options[1].Growth, 8);
        Assert.Equal("61h 15m 00s", result.Options[2].Duration);
        Assert.Equal(15171500, result.Docks.Sum(d => d.Total));
    }

    [Fact]
    public void ImportRetainsCardsTributesAndTotalsAfterReload()
    {
        var stats = StatsImport.Parse("""
            {"fishing_upgrades_array":[0,0,1],"fishing_regular_card_array":[2,1],
             "fishing_legendary_card_levels_array":[2],"fishing_legendary_tribute_levels_array":[3,0,0,0,0,2],
             "fishing_rod_power":20,"fishing_tick_reduction_seconds":40}
            """);
        var settings = new PlayerSettings { UseImport = true, Imported = stats };
        var result = new Fishing(PlayerSettings.Restore(settings.Encode()).Active);
        Assert.Equal(2, result.Unlocked);
        Assert.Equal(181000, result.Docks[0].Spent);
        Assert.Equal(4, result.Docks[0].Ticks);
        Assert.Equal(10 / 18d, result.Options.Single(x => x.Name == "Fishing Rod").Hours, 8);
    }

    [Fact]
    public void BoatAndRodLimitsControlAvailability()
    {
        var stats = StatsImport.Parse("""{"fishing_upgrades_array":[50,0,5]}""");
        Assert.DoesNotContain(new Fishing(stats).Options, x => x.Name == "Fishing Rod");
        stats["fishing_upgrades_array[12]"] = "1";
        var next = new Fishing(stats, 6).Options.Single(x => x.Name == "Fishing Rod");
        Assert.Equal(1560000, next.Cost);
        Assert.Equal(6, next.Dock);
        stats["fishing_upgrades_array[0]"] = "60";
        Assert.DoesNotContain(new Fishing(stats).Options, x => x.Name == "Fishing Rod");
    }

    [Fact]
    public void TierTwoPowerDependsOnCurrentDock()
    {
        var stats = StatsImport.Parse("""{"fishing_upgrades_array":[0,0,5,0,0,0,0,0,0,0,0,0,5]}""");
        double Growth(int dock) => new Fishing(stats, dock).Options.Single(x => x.Name == "Tier 2 Dock Power").Growth;
        Assert.Equal(0, Growth(0));
        Assert.Equal(.05, Growth(6));
    }

    [Fact]
    public void ManualBoostsAndEnhancementsCompound()
    {
        var stats = new Dictionary<string, string>
        {
            ["fishing_tick_factor"] = "3",
            ["fishing_enhance_array[0]"] = "2",
            ["fishing_bundle"] = "1"
        };
        var rod = new Fishing(stats).Options.Single(x => x.Name == "Fishing Rod");
        Assert.Equal(10 / (1.2 * 3 * 1.1 * 1.2), rod.Hours, 8);
    }

    [Fact]
    public void EveryPriceHasAnAccessibleFishWithBothBoatsCompleted()
    {
        int[] limits = [60, 50, 5, 40, 30, 20, 20, 30, 30, 25, 30, 25, 5, 20, 20, 20, 25, 30];
        var stats = limits.Select((value, i) => (Key: $"fishing_upgrades_array[{i}]", Value: value.ToString()))
            .ToDictionary(x => x.Key, x => x.Value);
        Assert.Empty(new Fishing(stats).Options);
        for (var i = 0; i < limits.Length; i++)
        {
            var key = $"fishing_upgrades_array[{i}]";
            for (var level = 0; level < limits[i]; level++)
            {
                stats[key] = level.ToString();
                var row = Assert.Single(new Fishing(stats).Options);
                Assert.True(row.Cost > 0 && double.IsFinite(row.Hours) && row.Hours > 0);
                Assert.InRange(row.Fish, 0, 43);
            }

            stats[key] = limits[i].ToString();
        }
    }

    [Theory]
    [InlineData("fishing_regular_card_array", 5)]
    [InlineData("fishing_upgrades_array", 61)]
    [InlineData("fishing_legendary_tribute_levels_array", 4)]
    public void RejectsOutOfRangeLevels(string key, int level) =>
        Assert.Throws<FormatException>(() => StatsImport.Parse($"{{\"{key}\":[{level}]}}"));
}
