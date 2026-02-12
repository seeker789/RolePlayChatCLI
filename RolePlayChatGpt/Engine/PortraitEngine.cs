using System.Net.Http;
using System.Text;
using System.Text.Json;
using VaelorinGame.Models;

namespace VaelorinGame.Engine
{
    internal static class PortraitEngine
    {
        // Best → fallback order
        private static readonly string[] ImageModelFallbackOrder =
        {
            "models/gemini-2.5-flash",                     // Best, multimodal
            "models/gemini-2.0-flash-preview-image-generation",
            "models/gemini-2.0-flash",
            "models/gemini-2.0-flash-lite",
            "models/gemini-2.0-flash-lite-001"
        };

        private static string BuildEndpoint(string model, string apiKey)
        {
            return $"https://generativelanguage.googleapis.com/v1/{model}:generateContent?key={apiKey}";
        }

        public static async Task GeneratePortrait(CharacterCard companion)
        {
            var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                Console.WriteLine("[System] GEMINI_API_KEY is not set.");
                return;
            }

            using var http = new HttpClient();

            string prompt = $"{companion.PortraitPrompt}, dark fantasy, detailed, dramatic lighting, portrait, high-resolution character art";

            string? workingModel = null;
            string? base64 = null;

            // Try each model until one succeeds
            foreach (var model in ImageModelFallbackOrder)
            {
                Console.WriteLine($"[System] Trying portrait generation with {model}...");

                var payload = new
                {
                    contents = new[]
                    {
                        new
                        {
                            role = "user",
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        responseMimeType = "image/png"
                    }
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var url = BuildEndpoint(model, apiKey);
                var res = await http.PostAsync(url, content);

                var body = await res.Content.ReadAsStringAsync();

                JsonDocument doc;
                try
                {
                    doc = JsonDocument.Parse(body);
                }
                catch
                {
                    Console.WriteLine($"[System] {model} returned invalid JSON. Trying next...");
                    continue;
                }

                // Error in response
                if (doc.RootElement.TryGetProperty("error", out var errRoot))
                {
                    string msg = errRoot.GetProperty("message").GetString() ?? "Unknown error";

                    if (msg.Contains("overloaded", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"[System] Model {model} overloaded. Trying next...");
                        continue;
                    }

                    Console.WriteLine($"[System] Error from {model}: {msg}");
                    continue;
                }

                // Extract image data
                try
                {
                    base64 = doc.RootElement
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("inlineData")
                        .GetProperty("data")
                        .GetString();

                    workingModel = model;
                    break;
                }
                catch
                {
                    Console.WriteLine($"[System] {model} returned no image. Trying next...");
                    continue;
                }
            }

            if (workingModel == null || base64 == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[System] All image models failed or overloaded.");
                Console.ResetColor();
                return;
            }

            // Save the PNG file
            string fileName = $"{companion.Id}_portrait.png";
            File.WriteAllBytes(fileName, Convert.FromBase64String(base64));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nPortrait generated using {workingModel}");
            Console.WriteLine($"Saved as: {fileName}\n");
            Console.ResetColor();
        }
    }
}
