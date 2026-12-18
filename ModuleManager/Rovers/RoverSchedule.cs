using System;
using System.Linq;

namespace ModuleManager.Rovers
{
    /// <summary>Which loading-screen animations run.</summary>
    public readonly struct LoadingModes
    {
        public readonly bool Nyan;
        public readonly bool NCats;
        public readonly bool NRovers;
        public readonly bool Crossing;

        public bool AnyAnimation => Nyan || NCats || NRovers || Crossing;

        public LoadingModes(bool nyan, bool nCats, bool nRovers, bool crossing)
        {
            Nyan = nyan;
            NCats = nCats;
            NRovers = nRovers;
            Crossing = crossing;
        }
    }

    public static class RoverSchedule
    {
        /// <summary>
        /// The cats fly on 1 April and 22 February. Opportunity's rover crosses the screen on 10 June,
        /// the day of its last contact in 2018. Each also has a command-line switch. The rover swarm and the
        /// cat swarm share one gravity system, so -nrovers replaces the cats.
        /// </summary>
        public static LoadingModes Modes(DateTime now, string[] args)
        {
            bool foolsDay = now.Month == 4 && now.Day == 1;
            bool catDay = now.Month == 2 && now.Day == 22;
            bool opportunityDay = now.Month == 6 && now.Day == 10;

            bool nRovers = args.Contains("-nrovers");
            return new LoadingModes(
                nyan: foolsDay || args.Contains("-nyan-nyan"),
                nCats: (catDay || args.Contains("-ncats")) && !nRovers,
                nRovers: nRovers,
                crossing: opportunityDay || args.Contains("-opportunity"));
        }
    }
}
