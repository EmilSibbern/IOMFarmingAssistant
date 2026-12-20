namespace Iom.Core;

public static class FloorShare
{
    // Floors!E:F in the v3.4.6 calculator.
    public static (double Primary, double Secondary) ForFloor(int floor)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(floor, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(floor, 132);

        return floor % 2 == 0 ? (0.5, 0.5) : (0.8, 0.2);
    }
}
