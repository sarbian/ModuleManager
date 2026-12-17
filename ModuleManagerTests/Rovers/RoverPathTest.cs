using Xunit;
using ModuleManager.Rovers;

namespace ModuleManagerTests.Rovers
{
    public class RoverPathTest
    {
        [Fact]
        public void Start_IsJustOffTheLeftEdge()
        {
            Assert.Equal(-92f, RoverPath.CrossingX(0, 1920, 92, 20));
        }

        [Fact]
        public void HalfWay_IsInTheMiddle()
        {
            Assert.Equal((1920f - 92f) / 2f, RoverPath.CrossingX(10, 1920, 92, 20), 2);
        }

        [Fact]
        public void JustBeforeTheEnd_IsAtTheRightEdge()
        {
            Assert.InRange(RoverPath.CrossingX(19.999f, 1920, 92, 20), 1919.5f, 1920.5f);
        }

        [Fact]
        public void AfterOneCrossing_StartsAgainFromTheLeft()
        {
            Assert.Equal(-92f, RoverPath.CrossingX(20, 1920, 92, 20), 3);
            Assert.Equal(RoverPath.CrossingX(5, 1280, 46, 20), RoverPath.CrossingX(45, 1280, 46, 20), 2);
        }
    }
}
