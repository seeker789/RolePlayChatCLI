using System;
using VaelorinGame.Engine;
using VaelorinGame.GameData;
using VaelorinGame.Models;
using SysEnvironment = System.Environment;

namespace VaelorinGame
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Use GEMINI API instead of OpenAI
            string? apiKey = SysEnvironment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                Console.WriteLine("ERROR: GEMINI_API_KEY is not set.");
                return;
            }

            // Load world + game data
            var world = WorldLoader.LoadWorld();
            var characters = CharacterLoader.LoadCharacters();
            var locations = LocationLoader.LoadLocations();
            var monsters = MonsterLoader.LoadMonsters();

            // Load or create a new game state
            var (player, memory, companion) =
                SaveLoadEngine.InitGameState(characters);

            // Initialize Gemini REST Chat Engine
            var chat = new ChatEngine(apiKey, companion, world, memory, player, locations);

            // Starting scenario text
            Console.WriteLine(world.StartScenario);
            Console.WriteLine("\nType /help for commands.\n");

            // Main game loop
            while (true)
            {
                if (player.CurrentHP <= 0)
                {
                    Console.WriteLine("\nYour vision darkens… you collapse.\n");
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("You: ");
                Console.ResetColor();

                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input.StartsWith("/"))
                {
                    bool cont = await Commands.Handle(
                        input, chat, player, locations, monsters, memory, companion);

                    if (!cont)
                        break;
                }
                else
                {
                    await chat.SendRPMessage(input);

                    // Random encounter chance after each message
                    EncounterEngine.TryRandomEncounter(player, locations, monsters);
                }
            }
        }
    }
}
