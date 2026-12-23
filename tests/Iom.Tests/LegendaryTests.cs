using Iom.Core;

namespace Iom.Tests;

public class LegendaryTests
{
    [Fact]
    public void SheetTotalsExcludeRegularGilds()
    {
        var fishing = new Fishing(Stats.Defaults());
        var progress = fishing.Legendary;
        Assert.Equal(22, progress.Missing);
        Assert.Equal(0, progress.Completed);
        Assert.Equal(14891000, progress.Remaining);
        Assert.Equal(280500, fishing.Docks.Sum(x => x.Total) - progress.Remaining);
        Assert.Equal(Fishing.Names, progress.Entries.Select(x => x.Dock));
        Assert.All(progress.Entries, x =>
        {
            Assert.Equal(3, x.Fish.Bonuses.Length);
            Assert.Equal((x.Index + 1) * 30000, x.Fish.GildCost);
            foreach (var tribute in new[] { x.Fish.First, x.Fish.Second })
            {
                Assert.Equal(4, tribute.Resources.Length);
                Assert.All(tribute.Resources, r => Assert.True(r.Amount > 0 && r.Name.Length > 0));
                Assert.NotEmpty(tribute.Rewards);
            }
        });
        Assert.Equal(("Pinnaclite bars", 5e18), progress.Entries[0].Fish.First.Resources[1]);
        Assert.Equal(("Turbanite bars", 250e30), progress.Entries[10].Fish.Second.Resources[1]);
        Assert.Contains("Unlock Golden Gem Bomb!", progress.Entries[6].Fish.Second.Rewards);
        Assert.Equal("Super Stonks Chance +0.60%", progress.Entries[10].Fish.Bonuses[2]);
    }

    [Theory]
    [InlineData(0, 0, 180000, 0)]
    [InlineData(1, 1, 180000, 1)]
    [InlineData(2, 2, 125000, 3)]
    [InlineData(3, 0, 30000, 3)]
    [InlineData(3, 4, 0, 4)]
    public void ManualProgressSurvivesReloadAndMatchesOptimal(int stage, int card, int remaining, int goals)
    {
        var profile = new PlayerSettings();
        profile.Manual["fishing_legendary_tribute_levels_array[0]"] = stage.ToString();
        profile.Manual["fishing_legendary_card_levels_array[0]"] = card.ToString();
        var result = new Fishing(PlayerSettings.Restore(profile.Encode()).Active);
        Assert.Equal(remaining, result.Legendary.Entries[0].Remaining);
        Assert.Equal(180000 - remaining, result.Docks[0].Spent);
        Assert.Equal(goals, result.Legendary.Completed);
    }

    [Fact]
    public void FullImportCompletesAllDocks()
    {
        var imported = StatsImport.Parse("""
            {"fishing_legendary_tribute_levels_array":[3.0,3,3,3,3,3,3,3,3,3,3],
             "fishing_legendary_card_levels_array":[2.0,3,4,2,2,2,2,2,2,2,2]}
            """);
        var result = new LegendaryFishing(imported);
        Assert.Equal(0, result.Missing);
        Assert.Equal(0, result.Remaining);
        Assert.Equal(44, result.Completed);
        Assert.All(result.Entries, x => Assert.True(x.Complete));
    }

    [Fact]
    public void FiltersCombineDockStageAndCaseInsensitiveSearch()
    {
        var result = new LegendaryFishing(StatsImport.Parse("""{"fishing_legendary_tribute_levels_array":[1]}"""));
        Assert.Single(result.Entries, x => x.Matches("Lake", "Caught", " TROUT "));
        Assert.DoesNotContain(result.Entries, x => x.Matches("Lake", "Uncaught", ""));
        Assert.DoesNotContain(result.Entries, x => x.Matches("Ocean", "Caught", "trout"));
        Assert.True(result.Entries[9].Matches("", "Needs gilding", "Solarys"));
        Assert.True(result.Entries[9].Matches("", "Tributes left", "Gobbous"));
    }
}
