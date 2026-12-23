using System.Text.Json;
using Iom.Core;

namespace Iom.Tests;

public class PlayerTests
{
    [Theory]
    [InlineData("manual_vein_gold", "101")]
    [InlineData("manual_vein_morph", "-1")]
    [InlineData("manual_w4_reduction", "10")]
    public void ManualOnlyControlsRejectOutOfRangeValues(string key, string value)
    {
        Assert.NotNull(Stats.ById[key].Validate(value));
        Assert.DoesNotContain(Stats.ExportFields, field => field.Key == key);
    }

    [Fact]
    public void MalformedInputIsExcludedFromDiagnostics()
    {
        var error = Assert.Throws<JsonException>(() => StatsImport.Parse("private-example"));
        Assert.Equal("Malformed profile JSON.", error.Message);
        Assert.Null(error.InnerException);
    }
    [Fact]
    public void ReadsOnlyRecognizedInputsWithoutInventingMissingValues()
    {
        var stats = StatsImport.Parse("""
            {"stats":{"worlds_unlocked":2,"golden_ore_chance":0,"ore_income_multi":null},
             "unknown":"ignored","drones_suit_owned_array":[0,0,0,0,true]}
            """);
        Assert.Equal(3, stats.Count);
        Assert.Equal("0", stats["golden_ore_chance"]);
        Assert.Equal("1", stats["drones_suit_owned_array[4]"]);
        Assert.False(stats.ContainsKey("drones_suit_owned_array[7]"));
        Assert.False(stats.ContainsKey("ore_income_multi"));
    }

    [Fact]
    public void UsesWorkbookOffsetsAndPreservesUncappedPercentages()
    {
        var stats = StatsImport.Parse("""
            {"void_portal_chance":150, "drones_suit_level_array":[0,0,0,0,2,0,0,4,0,0,8],
             "vein_researched_array":[true,1,0], "is_drone_void_equipped":false}
            """);
        Assert.Equal("150", stats["void_portal_chance"]);
        Assert.Equal("2", stats["drones_suit_level_array[4]"]);
        Assert.Equal("4", stats["drones_suit_level_array[7]"]);
        Assert.Equal("8", stats["drones_suit_level_array[10]"]);
        Assert.Equal("2", stats["vein_researched_array"]);
        Assert.Equal("0", stats["is_drone_void_equipped"]);
    }

    [Fact]
    public void AllMappedFieldsCanBeImportedTogether()
    {
        var input = new Dictionary<string, object>();
        foreach (var field in Stats.ExportFields)
            input[field.Key] = field.Index == null ? 1 : Enumerable.Repeat(1, 44).ToArray();

        var values = StatsImport.Parse(JsonSerializer.Serialize(input));
        Assert.Equal(191, values.Count);
        Assert.All(Stats.ExportFields, field => Assert.Equal("1", values[field.Id]));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("[]")]
    [InlineData("{\"worlds_unlocked\":5}")]
    [InlineData("{\"current_floor\":1.5}")]
    [InlineData("{\"current_floor\":1,\"current_floor\":2}")]
    [InlineData("{\"game_speed_multi\":\"NaN\"}")]
    [InlineData("{\"void_portal_chance\":-1}")]
    [InlineData("{\"worlds_unlocked\":2,\"drones_suit_owned_array\":1}")]
    public void RejectsInvalidProfiles(string json) =>
        Assert.Throws<FormatException>(() => StatsImport.Parse(json));

    [Fact]
    public void InvalidJsonCannotReplaceSavedSettings()
    {
        var settings = new PlayerSettings { Imported = StatsImport.Parse("{\"current_floor\":48}"), UseImport = true };
        var original = settings.Encode();
        Assert.Throws<JsonException>(() => settings = settings with { Imported = StatsImport.Parse("{") });
        Assert.Equal(original, settings.Encode());
    }

    [Fact]
    public void ReloadPreservesModeAndIndependentValues()
    {
        var data = new PlayerSettings { Imported = new() { ["worlds_unlocked"] = "3" }, UseImport = true };
        var restored = PlayerSettings.Restore(data.Encode());
        Assert.Equal("3", restored.Active["worlds_unlocked"]);
        var manual = restored with { UseImport = false };
        manual.Manual["worlds_unlocked"] = "2";
        Assert.Equal("2", PlayerSettings.Restore(manual.Encode()).Active["worlds_unlocked"]);
        Assert.Equal("3", restored.Active["worlds_unlocked"]);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("{}")]
    [InlineData("{\"Schema\":2,\"Manual\":{}}")]
    [InlineData("{\"Schema\":1,\"Manual\":{},\"UseImport\":true}")]
    [InlineData("{\"Schema\":1,\"Manual\":{\"current_floor\":\"-1\"}}")]
    public void RejectsBrokenOrFutureStorage(string json) =>
        Assert.Throws<JsonException>(() => PlayerSettings.Restore(json));
}
