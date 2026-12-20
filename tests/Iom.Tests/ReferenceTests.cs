using System.Globalization;
using Iom.Core;

namespace Iom.Tests;

public class ReferenceTests
{
    [Fact]
    public void OreIdsAndFloorAssignmentsFollowTheSource()
    {
        Assert.Equal(86, GameData.Ores.Count);
        Assert.Equal(86, GameData.Ores.Select(o => o.Name).Distinct().Count());
        foreach (var (index, ore) in GameData.Ores.Index())
        {
            Assert.Equal(index + 1, ore.Id);
            Assert.Equal(ore.Id switch { <= 26 => 1, <= 46 => 2, <= 66 => 3, _ => 4 }, ore.World);
            Assert.True(ore.Cost > 0 && double.IsFinite(ore.Health) && ore.Health > 0);
            Assert.InRange(ore.Reduction, 0, 1);
            Assert.True(ore.Crit is null or "Super" or "Ultra" or "Omega");
        }

        Assert.Equal(132, GameData.Floors.Count);
        foreach (var (index, floor) in GameData.Floors.Index())
        {
            var id = index + 1;
            Assert.Equal(id, floor.Id);
            Assert.Equal(id switch { <= 42 => 1, <= 72 => 2, <= 102 => 3, _ => 4 }, floor.World);
            Assert.Equal((id + 1) / 2 + Math.Max(0, (id - 13) / 6), floor.Primary);
            Assert.Equal(floor.Primary + 1, floor.Secondary);
            Assert.InRange(floor.Secondary, 2, GameData.Ores.Count);
            Assert.Equal(FloorShare.ForFloor(id), (floor.Share, floor.OtherShare));
        }
    }

    [Fact]
    public void VeinZonesCoverEveryFloorAndOreOnce()
    {
        var veins = GameData.Veins;
        Assert.Equal(21, veins.Count);
        var magma = veins.Single(v => v.Name == "Magma Vein");
        Assert.Equal((9, 18, 6, 10), (magma.Start, magma.End, magma.FirstOre, magma.LastOre));
        Assert.Equal(5, GameData.Floors[magma.Start - 1].Primary);
        Assert.Equal(21, veins.Select(v => v.Name).Distinct().Count());
        Assert.All(veins, v => Assert.True(v.Rarity > 0));
        Assert.Equal(Enumerable.Range(1, 132), veins.SelectMany(v => Enumerable.Range(v.Start, v.End - v.Start + 1)));
        Assert.Equal(Enumerable.Range(1, 86), veins.SelectMany(v => Enumerable.Range(v.FirstOre, v.LastOre - v.FirstOre + 1)));
    }

    [Fact]
    public void ModifierRangesAreUniqueAndBounded()
    {
        Assert.Equal(23, GameData.Modifiers.Select(m => (m.Kind, m.Start, m.End)).Distinct().Count());
        Assert.Equal(23, GameData.Modifiers.Count);
        foreach (var m in GameData.Modifiers)
        {
            Assert.InRange(m.Start, 1, 132);
            Assert.InRange(m.End, m.Start, 132);
            Assert.True(m.Kind is "GoldenFloor" or "Rainbow" or "GoldenOre" or "Prismatic" or "Portal" or "Speed");
            Assert.InRange(m.Value, m.Kind == "Prismatic" ? -1 : 0, 1);
        }
    }

    [Fact]
    public void ManualDefaultsMatchEveryCachedRate()
    {
        var rows = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "DefaultRates.csv")).Skip(1).ToArray();
        Assert.Equal(GameData.Floors.Count, rows.Length);
        var tin = GameData.Ores.Single(o => o.Name == "Tin");
        var stone = GameData.Veins.Single(v => v.Name == "Stone Vein");
        foreach (var (index, floor) in GameData.Floors.Index())
        {
            var expected = rows[index].Split(',').Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            Assert.Equal(7, expected.Length);
            Assert.Equal(floor.Id, expected[0]);
            var speed = GameData.Modifiers
                .Where(m => m.Kind == "Speed" && floor.Id >= m.Start && floor.Id <= m.End)
                .Aggregate(1.0, (value, m) => value * m.Value);
            var screens = 3600 / 1.25 * speed * (floor.World switch { 3 => 0.7, 4 => 0.2, _ => 1 });
            var share = floor.Primary == tin.Id ? floor.Share : floor.Secondary == tin.Id ? floor.OtherShare : 0;
            var ore = 10 * screens * share;
            var veins = floor.Id >= stone.Start && floor.Id <= stone.End ? screens / stone.Rarity : 0;

            // At zero portal chance the forced and ordinary rates must agree.
            double[] actual = [screens, screens, ore, ore, veins, veins];
            for (var i = 0; i < actual.Length; i++)
                Assert.True(Math.Abs(expected[i + 1] - actual[i]) < 1e-8,
                    $"Floor {floor.Id}, column {i + 2}: expected {expected[i + 1]}, calculated {actual[i]}");

            if (floor.Id is 1 or 2)
                Assert.Equal(floor.Id == 1 ? 0.8 : 0.5, ore / 28800, 8);
            Assert.Equal(floor.Id <= 8 ? 1 : 0, veins / 192, 8);
        }
    }
}
