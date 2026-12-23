using Iom.Core;

namespace Iom.Tests;

public class FishCardTests
{
    private static Fishing Profile(string json) => new(StatsImport.Parse(json));

    [Theory]
    [InlineData("Guppy", 1.2, .0007997067318, 884.3053486)]
    [InlineData("Bass", .7058823529, .0004277236128, 1608.840288)]
    [InlineData("Catfish", .4137931034, .0002279613596, 2974.423867)]
    [InlineData("Golden Trout", .2448979592, .0001226567449, 5485.042218)]
    public void LakeMatchesWorkbook(string name, double rate, double hourly, double sushi)
    {
        var result = new FishCards(new Fishing(Stats.Defaults()), new());
        Assert.Equal(55, result.Rows.Select(x => x.Name).Distinct().Count());
        Assert.Equal(11, result.Rows.Count(x => x.Legendary));
        Assert.Equal("Guppy", result.Best!.Name);
        Assert.Equal(1250, result.Best.Hours, 8);
        var row = Assert.Single(result.Rows, x => x.Name == name);
        Assert.Equal(rate, row.FishPerHour!.Value, 8);
        Assert.Equal(hourly, row.Hourly, 12);
        Assert.Equal(sushi, row.Sushi, 5);
    }

    [Fact]
    public void TierTwoAndVerySmallChancesStayPositive()
    {
        var fishing = Profile("""{"fishing_upgrades_array":[0,0,5,0,0,0,0,0,0,0,0,0,5]}""");
        var rows = new FishCards(fishing, new()).Rows;
        var cave = rows.Single(x => x.Name == "Stonescale Carp");
        Assert.Equal(10d / 27700 * 60 / 40, cave.FishPerHour!.Value, 15);
        Assert.Equal(2.443456029e-10, cave.Chance, 15);
        Assert.All(rows.Where(x => !x.Legendary), x =>
        {
            Assert.True(x.Hourly > 0 && x.Hourly <= 1);
            Assert.True(double.IsFinite(x.Sushi));
            Assert.True(double.IsFinite(x.Hours));
        });
    }

    [Fact]
    public void AllRegularYieldsMatchWorkbookRowFourteen()
    {
        // Only the two boat levels change so every dock is accessible.
        var fishing = Profile("""{"fishing_upgrades_array":[0,0,5,0,0,0,0,0,0,0,0,0,5]}""");
        var rows = new FishCards(fishing, new()).Rows.ToDictionary(x => x.Name);
        double[] expected =
        [
            1.2, 0.7058823529, 0.4137931034, 0.2448979592,
            0.3125, 0.1829268293, 0.1086956522, 0.0641025641,
            0.08771929825, 0.05154639175, 0.0303030303, 0.01785714286,
            0.02757352941, 0.01623376623, 0.009541984733, 0.005613772455,
            0.008417508418, 0.004949678271, 0.002910643252, 0.00171203561,
            0.002583979328, 0.001520912548, 0.0008944543828, 0.0005260389269,
            0.0005415162455, 0.0003185389679, 0.0001873594804, 0.0001102292769,
            0.0001815705856, 0.0001067995728, 0.00006281735853, 0.00003695263903,
            0.00006340349987, 0.00003729395092, 0.0000219380032, 0.00001290439136,
            0.00002277273193, 0.00001339557812, 0.000007863695937, 0.000004633204633,
            0.000008350219332, 0.000004901960784, 0.000002884615385, 0.000001700680272,
        ];
        for (var i = 0; i < expected.Length; i++)
        {
            var row = rows[FishCards.Names[i]];
            Assert.Equal(i / 4, row.Dock);
            Assert.InRange(Math.Abs(row.FishPerHour!.Value / expected[i] - 1), 0, 1e-8);
        }
    }

    [Fact]
    public void ManualAssignmentsUseOnlyAvailablePower()
    {
        var fishing = Profile("""{"fishing_upgrades_array":[0,2,1]}""");
        var settings = new CardSettings { Automatic = false, Fisherman = 1 };
        settings.Drones[0] = 2;
        var rows = new FishCards(fishing, settings).Rows;
        Assert.Equal(.72, rows.Single(x => x.Name == "Guppy").FishPerHour!.Value, 9);
        Assert.Equal(.3125, rows.Single(x => x.Name == "Sandscale Carp").FishPerHour!.Value, 9);
        settings.Drones[1] = 1;
        Assert.NotNull(new FishCards(fishing, settings).Error);
        settings.Drones[0] = -1;
        Assert.NotNull(new FishCards(fishing, settings).Error);
        settings.Drones[0] = settings.Drones[1] = 0;
        settings.Fisherman = -1;
        Assert.Null(new FishCards(fishing, settings).Best);
    }

    [Fact]
    public void AdvancedBonusesChangeClockTimeButNotSushiTicks()
    {
        var fishing = new Fishing(Stats.Defaults());
        var settings = new CardSettings { Angler = true, SuitLevel = 10, FuelGrade = 4, ActiveHours = 12 };
        var result = new FishCards(fishing, settings);
        Assert.Equal(2.2 * 7200 / 740, result.SuitTicks, 9);
        Assert.Equal(6 * 2.77 * 2.1 * 11 / 140 * 13.2 * .5, result.LootTicks, 9);
        Assert.True(result.Best!.Hours < 1250);
        Assert.Equal(884.3053486, result.Best.Sushi, 5);
        settings.SuitLevel = 29;
        Assert.NotNull(settings.Validate(fishing));
        settings.SuitLevel = 0;
        settings.ActiveHours = 25;
        Assert.NotNull(settings.Validate(fishing));
        settings.ActiveHours = 0;
        settings.SushiTicks = 0;
        Assert.NotNull(settings.Validate(fishing));
    }

    [Fact]
    public void ProgressionExcludesGildsCompletedAndLockedCards()
    {
        var fishing = Profile("""{"fishing_regular_card_array":[1,2,3,4]}""");
        var result = new FishCards(fishing, new());
        Assert.Equal("Bass", result.Best!.Name);
        Assert.Equal("Polychrome", result.Best.Target);
        Assert.Equal(20d / 170 / 16500, result.Best.Chance, 12);
        Assert.Contains(result.Rows, x => x.Name == "Guppy" && x.Reason == "Gild this card first");
        Assert.Contains(result.Rows, x => x.Name == "Catfish" && x.Reason == "Requires Volcano Tribute II");
        Assert.Contains(result.Rows, x => x.Name == "Golden Trout" && x.Reason == "Done");
        Assert.Contains(result.Rows, x => x.Name == "Rainbow Trout" && x.Reason!.Contains("Polychrome"));
    }

    [Fact]
    public void LegendaryRequiresPowerAndUsesSuitBonusAndInfernalDivisor()
    {
        var fishing = Profile("""
            {"fishing_regular_card_array":[3,3,3,3],"fishing_rod_power":980,
             "fishing_legendary_card_levels_array":[3],"fishing_legendary_tribute_levels_array":[0,0,0,0,0,0,0,3]}
            """);
        var settings = new CardSettings { Angler = true, FuelGrade = 4 };
        var legendary = new FishCards(fishing, settings).Rows.Single(x => x.Name == "Rainbow Trout");
        Assert.Equal(2 * 1.1 / 450000, legendary.Chance, 12);
        Assert.Equal("Infernal", legendary.Target);
        Assert.Null(legendary.FishPerHour);
        var weak = Profile("""{"fishing_regular_card_array":[3,3,3,3]}""");
        Assert.Contains(new FishCards(weak, settings).Rows, x => x.Legendary && x.Reason!.Contains("Golden Trout"));
    }
}
