namespace VaelorinGame.Models
{
    internal class PlayerState
    {
        public int MaxHP { get; set; }
        public int CurrentHP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public string CurrentLocationId { get; set; } = "watchtower";
    }
}
