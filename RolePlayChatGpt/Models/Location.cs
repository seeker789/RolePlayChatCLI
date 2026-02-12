namespace VaelorinGame.Models
{
    internal class Location
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Region { get; set; } = "";
        public string Description { get; set; } = "";
        public List<string> NeighborIds { get; set; } = new();
        public List<string> MonsterIds { get; set; } = new();
    }
}
