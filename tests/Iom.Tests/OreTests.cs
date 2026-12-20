using System.Globalization;
using Iom.Core;

namespace Iom.Tests;

public class OreTests
{
    [Fact]
    public void ImportedBombChoiceRequiresCraftingStatsAndRespondsToGold()
    {
        var settings = new PlayerSettings { UseImport = true, Imported = StatsImport.Parse(Export) };
        var tin = GameData.Ores[0];
        Assert.Null(Calculator(settings).RecommendedBomb(tin));
        foreach (var field in Stats.ExportFields.Where(s => s.Group == "Crafting"))
            settings.Imported[field.Key] = "0";
        settings.Imported["bar_craft_cost_multi"] = "1";
        settings.Imported["bomb_of_plenty_multi"] = "5";
        settings.Imported["bomb_of_plenty_make_gold_chance"] = "100";
        Assert.Equal("Bomb of Plenty", Calculator(settings).RecommendedBomb(tin));
        settings.Imported["bomb_transmuter_multi"] = "2";
        Assert.Equal("Transmuter Bomb", Calculator(settings).RecommendedBomb(tin));
        settings.Imported["free_craft_chance"] = "100";
        Assert.Null(Calculator(settings).RecommendedBomb(tin));
    }
    private const string Export = """
        {
            "worlds_unlocked":4,"current_floor":89,"game_speed_multi":1.05,"world_4_quest_progress":15,
            "ores_per_screen":12,"ore_income_multi":1.5,"is_drone_void_equipped_and_fueled":true,
            "void_portal_chance":50,"void_portal_base_multi":2,"void_portal_multi":4,
            "golden_void_portal_chance":50,"golden_void_portal_multi":3,
            "rainbow_void_portal_chance":25,"rainbow_void_portal_multi":2,
            "galactic_void_portal_chance":10,"galactic_void_portal_multi":4,
            "golden_floor_chance":20,"golden_floor_multi":3,"rainbow_floor_chance":30,"rainbow_floor_multi":2,
            "galactic_floor_chance":40,"galactic_floor_multi":2,"prismatic_floor_chance":50,"prismatic_floor_multi":3,
            "golden_ore_chance":50,"golden_ore_multi":3,"rainbow_ore_chance":25,"rainbow_ore_multi":2
        }
        """;

    private static PlayerSettings Manual(int world, params (string Key, string Value)[] edits)
    {
        var settings = new PlayerSettings();
        settings.Manual["worlds_unlocked"] = world.ToString();
        foreach (var (key, value) in edits) settings.Manual[key] = value;
        return settings;
    }

    private static OreCalculator Calculator(PlayerSettings settings) => new(new FarmingProfile(settings));

    [Theory]
    [InlineData("default", 1, 1, 23040, 23040, false)]
    [InlineData("manual", 1, 1, 46080, 86400, true)]
    [InlineData("imported", 47, 73, 389965.3632, 302396.01346723, false)]
    public void ReproducesWorkbookRatesAndAdvice(string scenario, int ore, int bestFloor,
        double baseRate, double droneRate, bool useDrone)
    {
        var profile = scenario switch
        {
            "manual" => Manual(2, ("is_drone_void_equipped", "1"), ("is_drone_void_equipped_and_fueled", "1"),
                ("void_fuel_grade", "1"), ("void_portal_chance", "25"),
                ("golden_floor_chance", "50"), ("golden_floor_multi", "3")),
            "imported" => new PlayerSettings { Imported = StatsImport.Parse(Export), UseImport = true },
            _ => Manual(1)
        };
        var result = Calculator(profile).Calculate(ore, true);
        Assert.Equal(useDrone, result.UseDrone);
        Assert.Equal(bestFloor, result.Ranking[0].Floor);
        Assert.Equal(baseRate, result.BaseRanking[0].Base, 6);
        Assert.Equal(droneRate, result.DroneRanking[0].WithDrone, 6);

        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "OreRates.csv"))
            .Where(s => s.StartsWith(scenario + ",", StringComparison.Ordinal))
            .Select(s => s.Split(',').Skip(1).Select(n => double.Parse(n, CultureInfo.InvariantCulture)).ToArray())
            .ToArray();
        Assert.Equal(rows.Length, result.Floors.Count);
        foreach (var (index, row) in rows.Index())
        {
            var actual = result.Floors[index];
            Assert.Equal(row[0], actual.Floor);
            Assert.Equal(row[1], actual.Base, 5);
            Assert.Equal(row[2], actual.WithDrone, 5);
        }

        foreach (var drone in new[] { false, true })
        {
            var column = drone ? 2 : 1;
            var expected = rows.Where(r => r[column] > 0).OrderByDescending(r => r[column]).ThenBy(r => r[0]);
            var actual = drone ? result.DroneRanking : result.BaseRanking;
            Assert.Equal(expected.Select(r => (int)r[0]), actual.Select(r => r.Floor));
        }
    }

    [Theory]
    [InlineData(1, 26, 42, 2880)]
    [InlineData(2, 46, 72, 2160)]
    [InlineData(3, 66, 102, 2016)]
    [InlineData(4, 86, 132, 576)]
    public void EnforcesWorldBoundaries(int world, int ore, int last, double speed)
    {
        var calculator = Calculator(Manual(world));
        var result = calculator.Calculate(ore);
        Assert.Equal(last, result.Floors.Count);
        Assert.Equal(speed, result.Floors[^1].Screens, 8);
        Assert.Throws<ArgumentOutOfRangeException>(() => calculator.Calculate(ore + 1));
    }

    [Fact]
    public void EarlierOresNeedOptInForWorldFour()
    {
        var calculator = Calculator(Manual(4));
        Assert.Equal(102, calculator.Calculate(1).Floors.Count);
        Assert.Equal(132, calculator.Calculate(1, true).Floors.Count);
    }

    [Fact]
    public void TiesUseLowerFloorAndZeroIncomeHasNoWinner()
    {
        var copper = Calculator(Manual(1)).Calculate(2);
        Assert.Equal(new[] { 3, 2, 4, 1 }, copper.Ranking.Select(r => r.Floor));
        Assert.Equal(0.8, copper.Ranking[0].Base / copper.Reference, 8);
        Assert.Empty(Calculator(Manual(2, ("ores_per_screen", "0"))).Calculate(1).Ranking);
        Assert.Throws<OverflowException>(() => Calculator(Manual(1, ("ore_income_multi", "1e308"))).Calculate(1));
    }

    [Fact]
    public void ZeroChanceFollowsWorkbookOwnershipWithoutClaimingExtraIncome()
    {
        var result = Calculator(Manual(2)).Calculate(1);
        Assert.True(result.UseDrone);
        Assert.Equal(result.BaseRanking[0].Base, result.DroneRanking[0].WithDrone);
        var imported = new PlayerSettings { UseImport = true, Imported = new() { ["worlds_unlocked"] = "2" } };
        Assert.False(Calculator(imported).Calculate(1).UseDrone);
    }

    [Fact]
    public void RawPortalChanceIsCappedAfterLocalPenalty()
    {
        var result = Calculator(Manual(4, ("is_drone_void_equipped", "1"), ("void_portal_chance", "150")))
            .Calculate(67);
        Assert.Equal(0.6, result.Floors[102].PortalChance, 8);
        Assert.Equal(1, result.Floors[106].PortalChance);
    }

    [Fact]
    public void ManualWorldFourBonusesStackOnlyWhenFueled()
    {
        var settings = Manual(4, ("is_drone_void_equipped", "1"), ("is_drone_void_equipped_and_fueled", "1"),
            ("is_drone_minotaur_equipped", "1"), ("is_drone_minotaur_equipped_and_fueled", "1"),
            ("void_portal_chance", "100"), ("manual_coal", "2"), ("manual_omni", "1"),
            ("manual_upgrade", "3"), ("manual_contract", "4"), ("manual_exchange", "5"), ("manual_hydra", "6"));
        var expected = 28800 * 0.9 * 3 * 1.0025 * 1.01 * 1.003 * 1.02 * 1.016 * 1.025 * 1.045;
        Assert.Equal(expected, Calculator(settings).Calculate(1).Floors[0].WithDrone, 7);
        settings.Manual["is_drone_void_equipped_and_fueled"] = "0";
        Assert.Equal(25920, Calculator(settings).Calculate(1).Floors[0].WithDrone, 7);
    }

    [Fact]
    public void OneShotNeedsStrictlyMoreDamageAndRequiredCrit()
    {
        var tin = GameData.Ores[0];
        Assert.Null(new FarmingProfile(Manual(1)).OneShot(tin));
        Assert.False(new FarmingProfile(Manual(1, ("bomb_damage", "10"))).OneShot(tin));
        Assert.True(new FarmingProfile(Manual(1, ("bomb_damage", "11"))).OneShot(tin));
        var lapis = GameData.Ores[26];
        var settings = Manual(2, ("bomb_damage", "300000000000"), ("bomb_super_crit_chance", "99"),
            ("bomb_super_crit_damage", "2"));
        Assert.False(new FarmingProfile(settings).OneShot(lapis));
        settings.Manual["bomb_super_crit_chance"] = "100";
        Assert.True(new FarmingProfile(settings).OneShot(lapis));
        Assert.False(new FarmingProfile(settings).OneShot(GameData.Ores[27]));
    }
}
