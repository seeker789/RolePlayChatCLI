using VaelorinGame.Models;

namespace VaelorinGame.GameData
{
    internal static class LocationLoader
    {
        public static Dictionary<string, Location> LoadLocations()
        {
            return new Dictionary<string, Location>
            {
                {
                    "watchtower",
                    new Location
                    {
                        Id = "watchtower",
                        Name = "Ruined Watchtower",
                        Region = "Moonspire Kingdom",
                        Description = "A decayed stone tower overlooking moonlit woods. Cold wind whispers through broken arches.",
                        NeighborIds = new List<string> { "moonspire_edge" },
                        MonsterIds = new List<string> { "nightfang_wolf" }
                    }
                },
                {
                    "moonspire_edge",
                    new Location
                    {
                        Id = "moonspire_edge",
                        Name = "Edge of Moonspire Forest",
                        Region = "Moonspire Kingdom",
                        Description = "Tall silverleaf trees and drifting mist. Shadows move where no creatures should be.",
                        NeighborIds = new List<string> { "watchtower", "deep_forest", "hollow_road" },
                        MonsterIds = new List<string> { "nightfang_wolf", "veil_sprite" }
                    }
                },
                {
                    "deep_forest",
                    new Location
                    {
                        Id = "deep_forest",
                        Name = "Deep Moonspire Forest",
                        Region = "Moonspire Kingdom",
                        Description = "The forest darkens here. Soft lights drift between trees like lost souls.",
                        NeighborIds = new List<string> { "moonspire_edge" },
                        MonsterIds = new List<string> { "nightfang_wolf", "veil_sprite", "shadow_stag" }
                    }
                },
                {
                    "hollow_road",
                    new Location
                    {
                        Id = "hollow_road",
                        Name = "Hollow Road",
                        Region = "Hollowveil Marsh",
                        Description = "A road sinking into fog. Waterlogged soil and ghostly reeds.",
                        NeighborIds = new List<string> { "moonspire_edge", "marsh_edge" },
                        MonsterIds = new List<string> { "bog_ghast" }
                    }
                },
                {
                    "marsh_edge",
                    new Location
                    {
                        Id = "marsh_edge",
                        Name = "Edge of Hollowveil Marsh",
                        Region = "Hollowveil Marsh",
                        Description = "Black water pools between twisted trees. Lantern-like wisps float quietly.",
                        NeighborIds = new List<string> { "hollow_road" },
                        MonsterIds = new List<string> { "bog_ghast", "willow_wraith" }
                    }
                }
            };
        }
    }
}
