using Iom.Core;

namespace Iom.Tests;

public class FloorShareTests
{
    [Theory]
    [InlineData(1, 0.8, 0.2)]
    [InlineData(2, 0.5, 0.5)]
    [InlineData(131, 0.8, 0.2)]
    [InlineData(132, 0.5, 0.5)]
    public void MatchesOreSplit(int floor, double primary, double secondary)
    {
        Assert.Equal((primary, secondary), FloorShare.ForFloor(floor));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(133)]
    public void RejectsUnknownFloors(int floor)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FloorShare.ForFloor(floor));
    }
}
