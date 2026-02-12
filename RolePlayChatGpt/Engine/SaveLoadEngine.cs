using System.Text.Json;
using VaelorinGame.Models;
using VaelorinGame.GameData;

namespace VaelorinGame.Engine
{
    internal static class SaveLoadEngine
    {
        private const string SaveFile = "vaelorin_save.json";

        public static (PlayerState player, MemoryState memory, CharacterCard companion)
            InitGameState(List<CharacterCard> characters)
        {
            Console.WriteLine("\n1) New Game");
            Console.WriteLine("2) Load Game");
            Console.Write("\nChoose: ");
            var choice = Console.ReadLine();

            if (choice == "2" && File.Exists(SaveFile))
            {
                try
                {
                    var json = File.ReadAllText(SaveFile);
                    var data = JsonSerializer.Deserialize<SaveData>(json);
                    if (data != null)
                    {
                        var comp = characters.Find(c => c.Id == data.CharacterId) ?? characters[0];
                        Console.WriteLine($"Loaded companion: {comp.Name}");
                        return (data.Player, data.Memory, comp);
                    }
                }
                catch
                {
                    Console.WriteLine("Save corrupted. Starting new game.");
                }
            }

            // NEW GAME
            Console.WriteLine("\nChoose your companion:\n");
            for (int i = 0; i < characters.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {characters[i].Name} — {characters[i].Title}");
            }

            int idx = 0;
            while (true)
            {
                Console.Write("\nEnter number: ");
                var inp = Console.ReadLine();
                if (int.TryParse(inp, out int n) && n >= 1 && n <= characters.Count)
                {
                    idx = n - 1;
                    break;
                }
                Console.WriteLine("Invalid.");
            }

            CharacterCard chosen = characters[idx];

            PlayerState player = new()
            {
                MaxHP = 30,
                CurrentHP = 30,
                Attack = 6,
                Defense = 2,
                CurrentLocationId = "watchtower"
            };

            MemoryState mem = new()
            {
                Affinity = 50
            };

            return (player, mem, chosen);
        }

        public static void SaveGame(MemoryState memory, PlayerState player, CharacterCard companion)
        {
            SaveData data = new()
            {
                Memory = memory,
                Player = player,
                CharacterId = companion.Id
            };

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(SaveFile, json);
        }
    }
}
