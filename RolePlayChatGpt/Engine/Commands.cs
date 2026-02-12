using VaelorinGame.Models;
using VaelorinGame.GameData;

namespace VaelorinGame.Engine
{
    internal static class Commands
    {
        public static async Task<bool> Handle(
            string input,
            ChatEngine chat,
            PlayerState player,
            Dictionary<string, Location> locations,
            Dictionary<string, Monster> monsters,
            MemoryState memory,
            CharacterCard companion)
        {
            switch (input.ToLower().Trim())
            {
                case "/help":
                    Console.WriteLine(@"
Commands:
/help       - show commands
/look       - describe current area
/where      - location info
/travel     - move to nearby area
/fight      - hunt for a monster
/portrait   - generate companion portrait
/save       - save game
/quit       - quit game
");
                    return true;

                case "/look":
                    ExplorationEngine.LookAround(player, locations);
                    return true;

                case "/where":
                    ExplorationEngine.PrintLocation(player, locations);
                    return true;

                case "/travel":
                    ExplorationEngine.Travel(player, locations);
                    return true;

                case "/fight":
                    EncounterEngine.ForceEncounter(player, locations, monsters);
                    return true;

                case "/portrait":
                    await PortraitEngine.GeneratePortrait(companion);
                    return true;


                case "/save":
                    SaveLoadEngine.SaveGame(memory, player, companion);
                    Console.WriteLine("Game saved.");
                    return true;

                case "/quit":
                    return false;

                default:
                    Console.WriteLine("Unknown command. Try /help.");
                    return true;
            }
        }
    }
}
