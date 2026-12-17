using System;
using Xunit;
using ModuleManager.Rovers;

namespace ModuleManagerTests.Rovers
{
    public class RoverScheduleTest
    {
        private static readonly DateTime OrdinaryDay = new DateTime(2027, 3, 15);
        private static readonly string[] NoArgs = new string[0];

        [Fact]
        public void OpportunityDay_StartsOnlyTheCrossing()
        {
            LoadingModes modes = RoverSchedule.Modes(new DateTime(2027, 6, 10), NoArgs);
            Assert.True(modes.Crossing);
            Assert.False(modes.Nyan);
            Assert.False(modes.NCats);
            Assert.False(modes.NRovers);
        }

        [Theory]
        [InlineData("-nyan-nyan")]
        [InlineData("-ncats")]
        [InlineData("-nrovers")]
        [InlineData("-opportunity")]
        public void AnyAnimation_WithEachSwitch(string arg)
        {
            Assert.True(RoverSchedule.Modes(OrdinaryDay, new[] { arg }).AnyAnimation);
        }

        [Fact]
        public void AnyAnimation_FalseOnAnOrdinaryDay()
        {
            Assert.False(RoverSchedule.Modes(OrdinaryDay, NoArgs).AnyAnimation);
        }

        [Fact]
        public void OpportunitySwitch_StartsTheCrossingOnAnyDay()
        {
            Assert.True(RoverSchedule.Modes(new DateTime(2027, 6, 11), new[] { "-opportunity" }).Crossing);
        }

        [Fact]
        public void DayBeforeOpportunityDay_StartsNothing()
        {
            LoadingModes modes = RoverSchedule.Modes(new DateTime(2027, 6, 9), NoArgs);
            Assert.False(modes.Crossing);
            Assert.False(modes.Nyan);
            Assert.False(modes.NCats);
            Assert.False(modes.NRovers);
        }

        [Fact]
        public void NRoversSwitch_StartsTheRoverSwarm()
        {
            LoadingModes modes = RoverSchedule.Modes(OrdinaryDay, new[] { "-nrovers" });
            Assert.True(modes.NRovers);
            Assert.False(modes.NCats);
        }

        [Fact]
        public void NRovers_WinsOverCatDay()
        {
            LoadingModes modes = RoverSchedule.Modes(new DateTime(2027, 2, 22), new[] { "-nrovers" });
            Assert.True(modes.NRovers);
            Assert.False(modes.NCats);
        }

        [Fact]
        public void NRovers_WinsOverNCatsSwitch()
        {
            LoadingModes modes = RoverSchedule.Modes(new DateTime(2027, 2, 22), new[] { "-ncats", "-nrovers" });
            Assert.True(modes.NRovers);
            Assert.False(modes.NCats);
        }

        [Fact]
        public void CatModes_AreUnchanged()
        {
            Assert.True(RoverSchedule.Modes(new DateTime(2027, 2, 22), NoArgs).NCats);
            Assert.True(RoverSchedule.Modes(new DateTime(2027, 4, 1), NoArgs).Nyan);
            Assert.True(RoverSchedule.Modes(OrdinaryDay, new[] { "-nyan-nyan" }).Nyan);
            Assert.True(RoverSchedule.Modes(OrdinaryDay, new[] { "-ncats" }).NCats);
            Assert.False(RoverSchedule.Modes(OrdinaryDay, NoArgs).NCats);
            Assert.False(RoverSchedule.Modes(OrdinaryDay, NoArgs).Nyan);
        }

        [Fact]
        public void OpportunityDay_AddsTheCrossingToTheCats()
        {
            LoadingModes modes = RoverSchedule.Modes(new DateTime(2027, 6, 10), new[] { "-ncats" });
            Assert.True(modes.Crossing);
            Assert.True(modes.NCats);
        }
    }
}
