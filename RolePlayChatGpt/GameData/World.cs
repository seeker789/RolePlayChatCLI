using VaelorinGame.Models;

namespace VaelorinGame.GameData
{
    internal static class WorldLoader
    {
        public static WorldState LoadWorld()
        {
            return new WorldState
            {
                Name = "Vaelorin",
                Tone = "Dark Fantasy – mysterious, dangerous, beautiful.",
                Regions = new List<string>
                {
                    "Moonspire Kingdom",
                    "Emberwild Frontier",
                    "Hollowveil Marsh",
                    "Sable Coast"
                },
                MagicRules =
                    "Magic flows from The Veil (Dream, Flame, Fog, Storm). " +
                    "All power has a cost.",
                StartScenario =
                    "You awaken at dusk in a ruined watchtower. The Moonspire Forest stretches below, whispering in the dark. Someone approaches..."
            };
        }
    }
}
