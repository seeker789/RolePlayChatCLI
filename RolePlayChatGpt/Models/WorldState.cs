namespace VaelorinGame.Models
{
    internal class WorldState
    {
        public string Name { get; set; } = "";
        public string Tone { get; set; } = "";
        public List<string> Regions { get; set; } = new();
        public string MagicRules { get; set; } = "";
        public string StartScenario { get; set; } = "";
    }
}
