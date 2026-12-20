using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iom.Core;

public record Ore(int Id, int World, string Name, int Cost, double Health, double Reduction, string? Crit);
public record Floor(int Id, int World, int Primary, int Secondary, double Share, double OtherShare);
public record Vein(string Name, int Start, int End, int Rarity, int FirstOre, int LastOre);
public record Modifier(int Start, int End, string Kind, double Value);

public static class GameData
{
    public const string SourceVersion = "3.4.6";
    public static IReadOnlyList<Ore> Ores { get; } = Load("Ores", DataContext.Default.OreArray);
    public static IReadOnlyList<Floor> Floors { get; } = Load("Floors", DataContext.Default.FloorArray);
    public static IReadOnlyList<Vein> Veins { get; } = Load("Veins", DataContext.Default.VeinArray);
    public static IReadOnlyList<Modifier> Modifiers { get; } = Load("Modifiers", DataContext.Default.ModifierArray);

    private static IReadOnlyList<T> Load<T>(string name, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T[]> type)
    {
        using var stream = typeof(GameData).Assembly.GetManifestResourceStream($"Iom.Core.Data.{name}.json")
                           ?? throw new InvalidDataException($"Missing {name} table.");
        return Array.AsReadOnly(JsonSerializer.Deserialize(stream, type)
                                ?? throw new InvalidDataException($"Empty {name} table."));
    }
}

[JsonSerializable(typeof(Ore[]))]
[JsonSerializable(typeof(Floor[]))]
[JsonSerializable(typeof(Vein[]))]
[JsonSerializable(typeof(Modifier[]))]
internal partial class DataContext : JsonSerializerContext;
