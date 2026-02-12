using VaelorinGame.Models;

namespace VaelorinGame.Engine
{
    internal static class CombatEngine
    {
        public static void RunCombat(PlayerState player, Monster baseMonster, Random rng)
        {
            Monster monster = baseMonster.Clone();

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"\n⚔ Combat begins! A {monster.Name} attacks!");
            Console.ResetColor();

            while (player.CurrentHP > 0 && monster.CurrentHP > 0)
            {
                Console.WriteLine($"\nYou: {player.CurrentHP}/{player.MaxHP} HP");
                Console.WriteLine($"{monster.Name}: {monster.CurrentHP}/{monster.MaxHP} HP");

                Console.Write("(A)ttack or (R)un: ");
                string? choice = Console.ReadLine()?.Trim().ToLower();

                if (choice == "r")
                {
                    if (rng.NextDouble() < 0.6)
                    {
                        Console.WriteLine("\nYou escape into the shadows.");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("\nThe creature blocks your escape!");
                    }
                }

                // Player attacks
                int playerDamage = Math.Max(1, player.Attack - monster.Defense + rng.Next(-1, 3));
                monster.CurrentHP -= playerDamage;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"You strike the {monster.Name} for {playerDamage} damage!");
                Console.ResetColor();

                if (monster.CurrentHP <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\nYou have defeated the {monster.Name}!");
                    Console.ResetColor();

                    // Small heal reward
                    int heal = 4;
                    player.CurrentHP = Math.Min(player.MaxHP, player.CurrentHP + heal);
                    Console.WriteLine($"You catch your breath and recover {heal} HP.\n");
                    break;
                }

                // Monster attacks
                int monsterDamage = Math.Max(1, monster.Attack - player.Defense + rng.Next(-1, 2));
                player.CurrentHP -= monsterDamage;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"The {monster.Name} hits you for {monsterDamage} damage!");
                Console.ResetColor();

                if (player.CurrentHP <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\nYou fall, vision fading into darkness…");
                    Console.ResetColor();
                    break;
                }
            }
        }
    }
}
