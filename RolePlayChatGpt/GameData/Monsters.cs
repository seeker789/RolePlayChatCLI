using VaelorinGame.Models;

namespace VaelorinGame.GameData
{
    internal static class MonsterLoader
    {
        public static Dictionary<string, Monster> LoadMonsters()
        {
            return new Dictionary<string, Monster>
            {
                {
                    "nightfang_wolf",
                    new Monster
                    {
                        Id = "nightfang_wolf",
                        Name = "Nightfang Wolf",
                        Description = "A wolf with silver fur and pale moonlit eyes.",
                        MaxHP = 18,
                        Attack = 5,
                        Defense = 2
                    }
                },
                {
                    "veil_sprite",
                    new Monster
                    {
                        Id = "veil_sprite",
                        Name = "Veil Sprite",
                        Description = "A flickering spirit-child of the Veil. Curious, unpredictable.",
                        MaxHP = 14,
                        Attack = 4,
                        Defense = 1
                    }
                },
                {
                    "shadow_stag",
                    new Monster
                    {
                        Id = "shadow_stag",
                        Name = "Shadow Stag",
                        Description = "A towering stag woven from darkness itself.",
                        MaxHP = 26,
                        Attack = 7,
                        Defense = 3
                    }
                },
                {
                    "bog_ghast",
                    new Monster
                    {
                        Id = "bog_ghast",
                        Name = "Bog Ghast",
                        Description = "A gaunt marsh creature smelling of rot and fog.",
                        MaxHP = 20,
                        Attack = 6,
                        Defense = 2
                    }
                },
                {
                    "willow_wraith",
                    new Monster
                    {
                        Id = "willow_wraith",
                        Name = "Willow Wraith",
                        Description = "A drifting marsh spirit with long veiled limbs.",
                        MaxHP = 22,
                        Attack = 7,
                        Defense = 3
                    }
                }
            };
        }
    }
}
