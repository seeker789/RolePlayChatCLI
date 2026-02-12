namespace VaelorinGame.Models
{
    internal class SaveData
    {
        public MemoryState Memory { get; set; } = new();
        public PlayerState Player { get; set; } = new();
        public string CharacterId { get; set; } = "";
    }
}
