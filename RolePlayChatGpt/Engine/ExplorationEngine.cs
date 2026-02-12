using VaelorinGame.Models;

namespace VaelorinGame.Engine
{
    internal static class ExplorationEngine
    {
        public static void PrintLocation(PlayerState player, Dictionary<string, Location> locations)
        {
            if (!locations.TryGetValue(player.CurrentLocationId, out var loc))
            {
                Console.WriteLine("You seem to be nowhere...");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\nLocation: {loc.Name} ({loc.Region})");
            Console.WriteLine(loc.Description + "\n");
            Console.ResetColor();
        }

        public static void LookAround(PlayerState player, Dictionary<string, Location> locations)
        {
            if (!locations.TryGetValue(player.CurrentLocationId, out var loc))
            {
                Console.WriteLine("Nothing responds to your gaze.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nYou look around: {loc.Description}");
            Console.ResetColor();
        }

        public static void Travel(PlayerState player, Dictionary<string, Location> locations)
        {
            if (!locations.TryGetValue(player.CurrentLocationId, out var current))
            {
                Console.WriteLine("You are lost.");
                return;
            }

            if (current.NeighborIds.Count == 0)
            {
                Console.WriteLine("\nThere is nowhere to travel from here.");
                return;
            }

            Console.WriteLine("\nPossible destinations:");
            for (int i = 0; i < current.NeighborIds.Count; i++)
            {
                string id = current.NeighborIds[i];
                var dest = locations[id];
                Console.WriteLine($"{i + 1}. {dest.Name} ({dest.Region})");
            }

            Console.Write("\nChoose destination: ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int idx) ||
                idx < 1 || idx > current.NeighborIds.Count)
            {
                Console.WriteLine("You hesitate and stay put.");
                return;
            }

            string newLocId = current.NeighborIds[idx - 1];
            player.CurrentLocationId = newLocId;

            var newLoc = locations[newLocId];

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\nYou travel to {newLoc.Name}...");
            Console.WriteLine(newLoc.Description + "\n");
            Console.ResetColor();
        }
    }
}
