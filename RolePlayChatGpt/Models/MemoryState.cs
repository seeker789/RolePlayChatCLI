namespace VaelorinGame.Models
{
    internal class MemoryState
    {
        public int Affinity { get; set; }
        public List<string> FactsAboutUser { get; set; } = new();
        public List<string> ImportantEvents { get; set; } = new();
    }
}
