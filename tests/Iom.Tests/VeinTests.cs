using System.Globalization;
using Iom.Core;

namespace Iom.Tests;

public class VeinTests
{
    private const string Export = """
        {
          "worlds_unlocked": 4,
          "current_floor": 89,
          "game_speed_multi": 1.05,
          "world_4_quest_progress": 15,
          "ores_per_screen": 12,
          "ore_income_multi": 1.5,
          "is_drone_void_equipped_and_fueled": true,
          "void_portal_chance": 150,
          "void_portal_base_multi": 2,
          "void_portal_multi": 4,
          "golden_void_portal_chance": 50,
          "golden_void_portal_multi": 3,
          "rainbow_void_portal_chance": 25,
          "rainbow_void_portal_multi": 2,
          "galactic_void_portal_chance": 10,
          "galactic_void_portal_multi": 4,
          "golden_floor_chance": 20,
          "golden_floor_multi": 3,
          "rainbow_floor_chance": 30,
          "rainbow_floor_multi": 2,
          "galactic_floor_chance": 40,
          "galactic_floor_multi": 2,
          "prismatic_floor_chance": 50,
          "prismatic_floor_multi": 3,
          "golden_ore_chance": 50,
          "golden_ore_multi": 3,
          "rainbow_ore_chance": 25,
          "rainbow_ore_multi": 2,
          "vein_spawn_rate_multi": 3,
          "vein_income_multi": 2,
          "golden_vein_chance": 50,
          "golden_vein_multi": 2,
          "rainbow_vein_chance": 30,
          "rainbow_vein_multi": 4,
          "gleaming_vein_chance": 20,
          "gleaming_vein_multi": 3,
          "vein_researched_array": 21,
          "vein_2x_spawn_array": 17
        }
        """;

    private static VeinCalculator Manual(int world, params (string Key, string Value)[] edits)
    {
        var settings = new PlayerSettings();
        settings.Manual["worlds_unlocked"] = world.ToString(CultureInfo.InvariantCulture);
        foreach (var (key, value) in edits) settings.Manual[key] = value;
        return new VeinCalculator(new FarmingProfile(settings));
    }

    private static VeinCalculator Import(string json = Export) =>
        new(new FarmingProfile(new PlayerSettings { Imported = StatsImport.Parse(json), UseImport = true }));

    [Theory]
    [InlineData("stone", 1, "1–8", 192, 192, false)]
    [InlineData("magma", 2, "18", 864, 1056, true)]
    [InlineData("industrial", 14, "85–88", 29079, 19356.392622180454, false)]
    [InlineData("importWonderland", 17, "109", 1625.7024, 1899.7566449577466, true)]
    [InlineData("importIndustrial", 14, "93", 2322.432, 3209.8802234754103, true)]
    public void ReproducesReferenceRates(string scenario, int vein, string floors, double off, double on, bool useDrone)
    {
        var calculator = scenario switch
        {
            "stone" => Manual(1),
            "magma" => Manual(2, ("is_drone_void_equipped", "1"), ("is_drone_void_equipped_and_fueled", "1"),
                ("void_fuel_grade", "1"), ("void_portal_chance", "25"),
                ("vein_spawn_rate_multi", "2"), ("vein_income_multi", "3")),
            "industrial" => Manual(3, ("is_drone_void_equipped", "1"), ("is_drone_void_equipped_and_fueled", "1"),
                ("void_fuel_grade", "2"), ("void_portal_chance", "50"), ("vein_spawn_rate_multi", "2"),
                ("vein_income_multi", "3"), ("golden_vein_chance", "25"), ("golden_vein_multi", "2"),
                ("rainbow_vein_chance", "40"), ("rainbow_vein_multi", "3"), ("gleaming_vein_chance", "50"),
                ("gleaming_vein_multi", "4"), ("manual_vein_morph", "10"), ("manual_vein_gold", "30"),
                ("golden_void_portal_chance", "50"), ("golden_void_portal_multi", "2")),
            _ => Import()
        };
        var result = calculator.Calculate(vein, true);
        Assert.Null(result.Unavailable);
        Assert.Equal(useDrone, result.UseDrone);
        Assert.Equal(floors, result.Ranking[0].Label);
        Assert.Equal(off, result.BaseRanking[0].Rate, 7);
        Assert.Equal(on, result.DroneRanking[0].Rate, 7);
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "VeinRates.csv"))
            .Where(s => s.StartsWith(scenario + ",", StringComparison.Ordinal))
            .Select(s => s.Split(',').Skip(1).Select(n => double.Parse(n, CultureInfo.InvariantCulture)).ToArray())
            .ToArray();
        Assert.Equal(rows.Length, result.Floors.Count);
        foreach (var (index, row) in rows.Index())
        {
            var actual = result.Floors[index];
            Assert.Equal(row[0], actual.Floor);
            Assert.Equal(row[1], actual.Base, 7);
            Assert.Equal(row[2], actual.WithDrone, 7);
        }

        foreach (var drone in new[] { false, true })
        {
            var column = drone ? 2 : 1;
            var expected = rows.Where(r => r[column] > 0).OrderByDescending(r => r[column]).ThenBy(r => r[0]);
            var actual = drone ? result.DroneRanking : result.BaseRanking;
            Assert.Equal(expected.Select(r => (int)r[0]), actual.SelectMany(g => g.Floors));
        }
    }

    [Theory]
    [InlineData(1, 6, 42)]
    [InlineData(2, 11, 72)]
    [InlineData(3, 16, 102)]
    [InlineData(4, 21, 132)]
    public void EnforcesWorldAndZoneBoundaries(int world, int lastVein, int cap)
    {
        var calculator = Manual(world);
        for (var id = 1; id <= 21; id++)
        {
            var result = calculator.Calculate(id, true);
            if (id > lastVein)
            {
                Assert.Contains("Unlock World", result.Unavailable);
                Assert.Empty(result.Ranking);
                continue;
            }

            var vein = GameData.Veins[id - 1];
            Assert.Equal(cap, result.Floors.Count);
            Assert.Equal(Enumerable.Range(vein.Start, vein.End - vein.Start + 1),
                result.Floors.Where(f => f.Base > 0).Select(f => f.Floor));
        }
    }

    [Fact]
    public void EarlierVeinsCanOptIntoWorldFour()
    {
        var calculator = Import();
        Assert.Equal(102, calculator.Calculate(14).Floors.Count);
        Assert.Contains(calculator.Calculate(14, true).Floors, r => r.Floor > 102 && r.WithDrone > 0);
        Assert.Equal(132, calculator.Calculate(17).Floors.Count);
        Assert.False(calculator.Calculate(17).Floors[108].InZone);
    }

    [Fact]
    public void ResearchAndSpawnCapsAreIndependent()
    {
        var calculator = Import("""{"vein_researched_array":[1,0],"vein_2x_spawn_array":[1,0]}""");
        Assert.Equal(384, calculator.Calculate(1).Ranking[0].Rate, 8);
        Assert.Contains("Research", calculator.Calculate(2).Unavailable);
        Assert.Empty(Manual(1, ("ores_per_screen", "0")).Calculate(1).Ranking);
        Assert.Empty(Manual(1, ("vein_income_multi", "0")).Calculate(1).Ranking);
        Assert.Equal(2, Manual(1, ("ores_per_screen", "2"), ("vein_spawn_rate_multi", "100")).Calculate(1).Spawn);
        Assert.Equal(12, Import().Calculate(1, morph: 1).Spawn);
    }

    [Theory]
    [InlineData("0.99", false)]
    [InlineData("1", false)]
    [InlineData("1.01", true)]
    public void PositiveChanceRequiresStrictImprovement(string strength, bool useDrone)
    {
        var result = Manual(2, ("is_drone_void_equipped", "1"), ("void_portal_chance", "50"),
            ("void_portal_base_multi", strength)).Calculate(1);
        Assert.Equal(useDrone, result.UseDrone);
    }

    [Fact]
    public void GoldenRainbowAndGleamingEffectsStack()
    {
        Assert.Equal(1, Manual(1).Calculate(1).Income);
        Assert.Equal(2, Manual(1, ("golden_vein_chance", "100"), ("golden_vein_multi", "2")).Calculate(1).Income);
        Assert.Equal(24, Manual(1, ("golden_vein_chance", "100"), ("golden_vein_multi", "2"),
            ("rainbow_vein_chance", "100"), ("rainbow_vein_multi", "3"), ("gleaming_vein_chance", "100"),
            ("gleaming_vein_multi", "4")).Calculate(1).Income);
        Assert.Equal(3, Manual(1, ("manual_vein_gold", "100"), ("golden_vein_multi", "3")).Calculate(1).Income);
    }

    [Fact]
    public void TiesUseAdjacentRelativeToleranceAndSortedFloorLabels()
    {
        static VeinRate Row(int floor, double value) => new(floor, true, 1, 0, 0, value, value);
        var groups = VeinCalculator.Rank([Row(9, 1), Row(2, 1 - 8e-10), Row(7, 1 - 16e-10), Row(1, 0.9)], false);
        Assert.Equal("2, 7, 9", groups[0].Label);
        Assert.Equal("1", groups[1].Label);
    }
}
