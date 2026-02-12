using VaelorinGame.Models;

namespace VaelorinGame.Engine
{
    internal static class EncounterEngine
    {
        private static readonly Random _rng = new();

        public static void TryRandomEncounter(
            PlayerState player,
            Dictionary<string, Location> locations,
            Dictionary<string, Monster> monsters)
        {
            if (!locations.TryGetValue(player.CurrentLocationId, out var loc))
                return;

            if (loc.MonsterIds.Count == 0)
                return;

            // ~30% chance
            if (_rng.NextDouble() < 0.3)
            {
                string id = loc.MonsterIds[_rng.Next(loc.MonsterIds.Count)];
                var monster = monsters[id];

                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine($"\n⚔ A {monster.Name} emerges! {monster.Description}");
                Console.ResetColor();

                CombatEngine.RunCombat(player, monster, _rng);
            }
        }

        public static void ForceEncounter(
            PlayerState player,
            Dictionary<string, Location> locations,
            Dictionary<string, Monster> monsters)
        {
            if (!locations.TryGetValue(player.CurrentLocationId, out var loc))
            {
                Console.WriteLine("You sense no enemies in this void.");
                return;
            }

            if (loc.MonsterIds.Count == 0)
            {
                Console.WriteLine("This place is eerily calm… no monsters around.");
                return;
            }

            string id = loc.MonsterIds[_rng.Next(loc.MonsterIds.Count)];
            var monster = monsters[id];

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"\n⚔ You hunt for danger… and find a {monster.Name}! {monster.Description}");
            Console.ResetColor();

            CombatEngine.RunCombat(player, monster, _rng);
        }
    }
}
