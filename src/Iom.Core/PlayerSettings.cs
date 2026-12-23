using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iom.Core;

internal static class ProfileJson
{
    public static JsonDocument Read(string json)
    {
        try
        {
            return JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            // Do not include any part of the player export in a diagnostic.
            throw new JsonException("Malformed profile JSON.");
        }
    }
}

public record PlayerSettings
{
    public int Schema { get; init; } = 1;
    public Dictionary<string, string> Manual { get; init; } = Stats.Defaults();
    public Dictionary<string, string>? Imported { get; init; }
    public bool UseImport { get; init; }

    [JsonIgnore]
    public IReadOnlyDictionary<string, string> Active => UseImport ? Imported! : Manual;

    public string Encode() => JsonSerializer.Serialize(this, SettingsContext.Default.PlayerSettings);

    public static PlayerSettings Restore(string json)
    {
        using var doc = ProfileJson.Read(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("Schema", out var schema)
            || schema.ValueKind != JsonValueKind.Number || !schema.TryGetInt32(out var version) || version != 1
            || !root.TryGetProperty("Manual", out _))
            throw new JsonException();

        var data = root.Deserialize(SettingsContext.Default.PlayerSettings)!;
        if (data.Manual is null || data.UseImport && data.Imported is null || data.Imported?.Count == 0)
            throw new JsonException();

        foreach (var (id, value) in data.Manual.Concat(data.Imported ?? []))
            if (!Stats.ById.TryGetValue(id, out var field) || value is null || field.Validate(value) != null)
                throw new JsonException();

        return data;
    }
}

[JsonSerializable(typeof(PlayerSettings))]
internal partial class SettingsContext : JsonSerializerContext;

public record ImportPreview(Dictionary<string, string> Values, IReadOnlyList<string> Warnings);

public static class StatsImport
{
    // Callers without a review screen must never silently discard invalid fields.
    public static Dictionary<string, string> Parse(string json) => ReadExport(json, false).Values;

    public static ImportPreview Review(string json) => ReadExport(json, true);

    private static ImportPreview ReadExport(string json, bool allowWarnings)
    {
        if (json.Length > 2_000_000)
            throw new FormatException("Export exceeds the 2 million character limit.");

        using var doc = ProfileJson.Read(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
            throw new FormatException("Paste a JSON object from EXPORTSTATS.");

        var result = new Dictionary<string, string>();
        var warnings = new List<string>();
        var seen = new HashSet<string>();
        Read(doc.RootElement);
        if (result.Keys.All(k => k == "version"))
            throw new FormatException("No valid player stats found. Check that you copied the game export.");

        return new ImportPreview(result, warnings);

        void Read(JsonElement obj)
        {
            foreach (var property in obj.EnumerateObject())
            {
                var fields = Stats.ExportFields.Where(s => s.Key.Equals(property.Name, StringComparison.OrdinalIgnoreCase));
                if (property.Value.ValueKind == JsonValueKind.Object && !fields.Any())
                {
                    Read(property.Value);
                    continue;
                }

                foreach (var field in fields)
                {
                    var value = property.Value;
                    if (value.ValueKind == JsonValueKind.Null) continue;
                    if (!seen.Add(field.Id))
                        throw new FormatException($"Duplicate field — {field.Label}.");

                    try
                    {
                        if (field.Index is int index)
                        {
                            if (value.ValueKind != JsonValueKind.Array)
                                throw new FormatException("Expected a list.");
                            if (value.GetArrayLength() <= index) continue;
                            value = value[index];
                        }

                        if (value.ValueKind == JsonValueKind.Null) continue;
                        result.Add(field.Id, ConvertValue(field, value));
                    }
                    catch (FormatException ex)
                    {
                        var message = $"{field.Label} — {ex.Message}";
                        if (!allowWarnings || field.Key is "worlds_unlocked" or "current_floor" or "game_speed_multi")
                            throw new FormatException(message);
                        warnings.Add(message);
                    }
                }
            }
        }
    }

    private static string ConvertValue(Stat field, JsonElement value)
    {
        string text;
        if (value.ValueKind == JsonValueKind.Array && field.Key is "vein_researched_array" or "vein_2x_spawn_array")
            text = value.EnumerateArray().Count(Enabled).ToString();
        else if (field.Kind == StatKind.Flag)
            text = Enabled(value) ? "1" : "0";
        else if (value.ValueKind is JsonValueKind.Number or JsonValueKind.String)
            text = value.ToString().Trim();
        else
            throw new FormatException("Expected a number or text.");

        // EXPORTSTATS can keep counting down after Golden Steak expires.
        if (field.Id == "item_uptime_array[25]" &&
            double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var timer) &&
            double.IsFinite(timer) && timer < 0)
            return "0";

        if (field.Validate(text) is string error)
            throw new FormatException(error);
        return text;
    }

    private static bool Enabled(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number) && number is 0 or 1)
            return number == 1;
        return value.ToString().ToLowerInvariant() switch
        {
            "true" or "1" => true,
            "false" or "0" => false,
            _ => throw new FormatException("A switch or research flag must be true, false, 1 or 0.")
        };
    }
}
