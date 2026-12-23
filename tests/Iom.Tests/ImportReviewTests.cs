using System.Text.Json;
using Iom.Core;

namespace Iom.Tests;

public class ImportReviewTests
{
    private static string ExportWithTimer(object timer)
    {
        var times = new object[26];
        times[25] = timer;
        return JsonSerializer.Serialize(new { stats = new { current_floor = 8, item_uptime_array = times } });
    }

    [Theory]
    [InlineData(-.75, "0")]
    [InlineData("-1.5e-3", "0")]
    [InlineData(0, "0")]
    [InlineData(2.75, "2.75")]
    public void TimerNormalizationIsLimitedToImports(object timer, string expected)
    {
        var json = ExportWithTimer(timer);
        var preview = StatsImport.Review(json);
        Assert.Empty(preview.Warnings);
        const string key = "item_uptime_array[25]";
        Assert.Equal(expected, preview.Values[key]);
        Assert.Equal(expected, StatsImport.Parse(json)[key]);
        Assert.NotNull(Stats.ById[key].Validate("-1"));
        var profile = new PlayerSettings { Imported = preview.Values, UseImport = true };
        Assert.Equal(expected, PlayerSettings.Restore(profile.Encode()).Active[key]);
    }

    [Fact]
    public void PreviewSkipsOnlyInvalidOptionalFieldsAndNeverEchoesInput()
    {
        var preview = StatsImport.Review("""
            {"stats":{"current_floor":4,"golden_ore_chance":-1,"is_drone_void_equipped":"private-example",
             "fishing_regular_card_array":[2,9,1],"void_portal_chance":0}}
            """);
        Assert.Equal(3, preview.Warnings.Count);
        Assert.Contains(preview.Warnings, x => x.Contains("Golden Ore Chance"));
        Assert.Contains(preview.Warnings, x => x.Contains("Bass"));
        Assert.DoesNotContain(preview.Warnings, x => x.Contains("private-example"));
        Assert.Equal(4, preview.Values.Count);
        Assert.Equal("1", preview.Values["fishing_regular_card_array[2]"]);
        Assert.Equal("0", preview.Values["void_portal_chance"]);
        Assert.False(preview.Values.ContainsKey("golden_ore_chance"));
    }

    [Theory]
    [InlineData("NaN")]
    [InlineData("-Infinity")]
    [InlineData("1,2")]
    public void MalformedTimersAreNotTreatedAsExpired(string timer)
    {
        var preview = StatsImport.Review(ExportWithTimer(timer));
        Assert.Single(preview.Warnings);
        Assert.Single(preview.Values);
        Assert.Equal("8", preview.Values["current_floor"]);
    }

    [Theory]
    [InlineData("{\"worlds_unlocked\":5,\"current_floor\":2}")]
    [InlineData("{\"current_floor\":0,\"golden_ore_chance\":1}")]
    [InlineData("{\"game_speed_multi\":0,\"current_floor\":2}")]
    [InlineData("{\"version\":\"1\",\"golden_ore_chance\":-1}")]
    [InlineData("{\"current_floor\":1,\"golden_ore_chance\":-1,\"GOLDEN_ORE_CHANCE\":1}")]
    public void CriticalInvalidDuplicateOrEmptyExportsBlockReview(string json) =>
        Assert.Throws<FormatException>(() => StatsImport.Review(json));

    [Fact]
    public void MalformedJsonBlocksReview() =>
        Assert.Throws<JsonException>(() => StatsImport.Review("{"));
}
