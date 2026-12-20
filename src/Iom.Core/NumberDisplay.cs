using System.Globalization;

namespace Iom.Core;

public enum Notation
{
    Gaming,
    Scientific,
    Standard
}

public sealed record NumberDisplay(Notation Mode = Notation.Gaming, int Places = 2)
{
    private static readonly string[] Units =
        ["", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"];

    public string Format(double value)
    {
        if (!double.IsFinite(value)) return "—";
        if (value == 0) return "0";
        if (value < 0) return "-" + Format(-value);

        var digits = Math.Clamp(Places, 0, 3);
        if (Mode == Notation.Scientific)
            return Scientific(value, digits);

        if (Mode == Notation.Standard)
        {
            var grouped = value.ToString($"N{digits}", CultureInfo.InvariantCulture);
            var result = digits == 0 ? grouped : Trim(grouped);
            return result == "0" ? Scientific(value, digits) : result;
        }

        // Scale in thousands without computing powers beyond the double range.
        var group = 0;
        while (value >= 1000)
        {
            value /= 1000;
            group++;
        }

        var rounded = Math.Round(value, digits, MidpointRounding.AwayFromZero);
        if (rounded == 0) return Scientific(value, digits);
        if (rounded >= 1000)
        {
            rounded = 1;
            group++;
        }

        return rounded.ToString(CultureInfo.InvariantCulture) + Suffix(group);
    }

    private static string Suffix(int group)
    {
        if (group < Units.Length) return Units[group];
        var index = group - Units.Length;
        return $"{(char)('a' + index / 26)}{(char)('a' + index % 26)}";
    }

    private static string Scientific(double value, int digits)
    {
        var parts = value.ToString($"E{digits}", CultureInfo.InvariantCulture).Split('E');
        var exponent = int.Parse(parts[1], CultureInfo.InvariantCulture);
        return $"{Trim(parts[0])}E{(exponent >= 0 ? "+" : "")}{exponent}";
    }

    private static string Trim(string value) => value.TrimEnd('0').TrimEnd('.');
}
