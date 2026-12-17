using System;
using System.Collections.Generic;

namespace ModuleManager
{
    /// <summary>A line suggesting KSP Retooled, shown above MM's loading text when loading takes a while on KSP before 1.13.</summary>
    public static class RetooledTip
    {
        public static readonly IReadOnlyList<string> Tips = new[]
        {
            "Is your loading slow? Try KSP Retooled.",
            "Loading slowly? Try KSP Retooled.",
            "Slow loading? Try KSP Retooled.",
            "With KSP Retooled, you'd be playing by now.",
            "With KSP Retooled, this would already be loaded.",
            "Tired of waiting? KSP Retooled loads much faster.",
            "Still loading? KSP Retooled would be done by now.",
            "This loading screen would be long gone with KSP Retooled.",
            "Kerbals hate waiting too. Try KSP Retooled.",
            "Time for a coffee... or for KSP Retooled.",
            "Jeb got bored waiting. He switched to KSP Retooled.",
            "You could have been in orbit already with KSP Retooled.",
            "KSP Retooled: less loading, more launching.",
            "Waiting is not rocket science. Try KSP Retooled.",
            "Your rocket is ready. KSP isn't. Try KSP Retooled.",
            "Somewhere, a KSP Retooled player is already in orbit.",
            "Fun fact: KSP Retooled would have finished loading by now.",
            "This loading bar could be shorter. Try KSP Retooled.",
            "Val says: KSP Retooled loads faster. Val is always right.",
            "Loading... still loading... or try KSP Retooled.",
            "KSP Retooled: same Kerbals, less waiting.",
            "Bill is still tightening the bolts. With KSP Retooled, he'd be done.",
        };

        private static readonly TimeSpan ShowAfter = TimeSpan.FromSeconds(10);

        /// <summary>KSP Retooled reports 1.13 or later, so the tip is for the versions before it; -ilikeitslow turns it off.</summary>
        public static bool Applies(int major, int minor, string[] args) =>
            major == 1 && minor < 13 && Array.IndexOf(args, "-ilikeitslow") < 0;

        public static bool ShowNow(TimeSpan loadingTime) => loadingTime >= ShowAfter;

        public static string Pick(Random random) => Tips[random.Next(Tips.Count)];
    }
}
