using System.Globalization;

namespace Iom.Core;

public record Recommendation(string? Floors, double Rate, bool Drone, string? Message)
{
    public string FloorLabel => Floors == null ? "" : Floors.Contains('–') || Floors.Contains(',')
        ? $"Floors {Floors}" : $"Floor {Floors}";

    public static string Format(double value) => value.ToString(
        value >= 1e9 || value is > 0 and < 0.001 ? "0.###E+0" : "#,0.###", CultureInfo.InvariantCulture);
}

public sealed class FarmingOverview(FarmingProfile profile)
{
    private static readonly Recommendation Overflow = new(null, 0, false, "Reduce the multipliers in My stats to calculate a rate.");

    public Recommendation Ore(int id, bool includeWorldFour)
    {
        try
        {
            var result = new OreCalculator(profile).Calculate(id, includeWorldFour);
            var best = result.Ranking.FirstOrDefault();
            return best == null
                ? new Recommendation(null, 0, false, "No positive yield. Check ores per screen and ore income.")
                : new Recommendation(best.Floor.ToString(), best.Rate(result.UseDrone), result.UseDrone,
                    best.OneShot == false ? "Extra hits may reduce this rate." : null);
        }
        catch (OverflowException)
        {
            return Overflow;
        }
    }

    public Recommendation Vein(int id, bool includeWorldFour, double? morph, double? gold)
    {
        try
        {
            var result = new VeinCalculator(profile).Calculate(id, includeWorldFour, morph, gold);
            var best = result.Ranking.FirstOrDefault();
            return new Recommendation(best?.Label, best?.Rate ?? 0, result.UseDrone, result.Unavailable);
        }
        catch (OverflowException)
        {
            return Overflow;
        }
    }
}
