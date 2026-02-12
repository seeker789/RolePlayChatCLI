using System.Net.Http;
using System.Text;
using System.Text.Json;
using VaelorinGame.GameData;
using VaelorinGame.Models;

namespace VaelorinGame.Engine
{
    internal class ChatEngine
    {
        private readonly string _apiKey;
        private readonly CharacterCard _companion;
        private readonly WorldState _world;
        private readonly MemoryState _memory;
        private readonly PlayerState _player;
        private readonly Dictionary<string, Location> _locations;

        // Model fallback order (best → fallback)
        private static readonly string[] ModelFallbackOrder =
        {
            "models/gemini-2.5-flash",
            "models/gemini-2.0-flash",
            "models/gemini-2.0-flash-lite",
            "models/gemini-2.0-flash-lite-001",
            "models/gemini-2.5-flash-lite"
        };

        public ChatEngine(
            string apiKey,
            CharacterCard companion,
            WorldState world,
            MemoryState memory,
            PlayerState player,
            Dictionary<string, Location> locations)
        {
            _apiKey = apiKey;
            _companion = companion;
            _world = world;
            _memory = memory;
            _player = player;
            _locations = locations;
        }

        // Builds the prompt to send to Gemini
        private string BuildPrompt(string userInput)
        {
            var loc = _locations[_player.CurrentLocationId];

            return $@"
You are a dark fantasy companion in the world of Vaelorin.

COMPANION:
Name: {_companion.Name}
Title: {_companion.Title}
Personality: {_companion.Personality}
Brokenness: {_companion.Brokenness}
Backstory: {_companion.Backstory}

WORLD:
Location: {loc.Name}
Description: {loc.Description}

USER SAYS:
{userInput}

ROLEPLAY RULES:
- Speak in dark fantasy style.
- 2–5 paragraphs.
- Stay in character.
- No modern references.
- No explicit content.
";
        }

        // Constructs endpoint URL per model
        private static string BuildEndpoint(string model, string apiKey)
        {
            return $"https://generativelanguage.googleapis.com/v1/{model}:generateContent?key={apiKey}";
        }

        // Sends a message with fallback model system
        public async Task SendRPMessage(string userInput)
        {
            using var http = new HttpClient();

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new { text = BuildPrompt(userInput) }
                        }
                    }
                }
            };

            string json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            string? workingModel = null;
            string responseText = "";

            // Fallback loop
            foreach (var model in ModelFallbackOrder)
            {
                string url = BuildEndpoint(model, _apiKey);

                var res = await http.PostAsync(url, content);
                string body = await res.Content.ReadAsStringAsync();

                JsonDocument doc;
                try { doc = JsonDocument.Parse(body); }
                catch
                {
                    Console.WriteLine($"[System] Invalid JSON from {model}. Trying next...");
                    continue;
                }

                // Error block
                if (doc.RootElement.TryGetProperty("error", out var err))
                {
                    string msg = err.GetProperty("message").GetString() ?? "Unknown error";

                    if (msg.Contains("overloaded", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"[System] {model} overloaded. Trying next...");
                        continue;
                    }

                    Console.WriteLine($"[System] Error from {model}: {msg}");
                    continue;
                }

                // Extract normal text
                try
                {
                    responseText = doc.RootElement
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString() ?? "";

                    workingModel = model;
                    break; // SUCCESS
                }
                catch
                {
                    Console.WriteLine($"[System] Could not read response from {model}. Trying next...");
                    continue;
                }
            }

            if (workingModel == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[System] All models overloaded. Try again in a moment.\n");
                Console.ResetColor();
                return;
            }

            // Success — show which model handled the response
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n[Using: {workingModel}]\n");
            Console.ResetColor();

            // Display companion name
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write($"{_companion.Name}: ");
            Console.ResetColor();

            // Simulated streaming (typing effect)
            foreach (char c in responseText)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write(c);
                Console.ResetColor();
                await Task.Delay(10);
            }

            Console.WriteLine();
        }
    }
}
