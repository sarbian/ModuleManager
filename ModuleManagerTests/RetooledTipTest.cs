using System;
using System.Linq;
using Xunit;
using ModuleManager;

namespace ModuleManagerTests
{
    public class RetooledTipTest
    {
        [Theory]
        [InlineData(1, 8)]
        [InlineData(1, 12)]
        public void Applies_BeforeKsp113(int major, int minor)
        {
            Assert.True(RetooledTip.Applies(major, minor, new[] { "KSP_x64.exe", "-ncats" }));
        }

        [Fact]
        public void DoesNotApply_WithILikeItSlow()
        {
            Assert.False(RetooledTip.Applies(1, 12, new[] { "KSP_x64.exe", "-ilikeitslow" }));
        }

        [Theory]
        [InlineData(1, 13)]
        [InlineData(1, 14)]
        [InlineData(2, 0)]
        public void DoesNotApply_FromKsp113(int major, int minor)
        {
            Assert.False(RetooledTip.Applies(major, minor, new[] { "KSP_x64.exe" }));
        }

        [Fact]
        public void ShowsAfterTenSeconds()
        {
            Assert.False(RetooledTip.ShowNow(TimeSpan.FromSeconds(9.9)));
            Assert.True(RetooledTip.ShowNow(TimeSpan.FromSeconds(10)));
        }

        [Fact]
        public void Pick_ReturnsEveryTip()
        {
            Random random = new Random(1);
            string[] picked = Enumerable.Range(0, 500).Select(_ => RetooledTip.Pick(random)).Distinct().ToArray();
            Assert.Equal(RetooledTip.Tips.OrderBy(t => t), picked.OrderBy(t => t));
        }

        [Fact]
        public void Tips_AllNameKspRetooled()
        {
            Assert.Equal(22, RetooledTip.Tips.Count);
            Assert.All(RetooledTip.Tips, t => Assert.Contains("KSP Retooled", t));
        }
    }
}
