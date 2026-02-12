namespace VaelorinGame.Models
{
    internal class Monster
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int MaxHP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int CurrentHP { get; set; }

        public Monster Clone()
        {
            return new Monster
            {
                Id = Id,
                Name = Name,
                Description = Description,
                MaxHP = MaxHP,
                Attack = Attack,
                Defense = Defense,
                CurrentHP = MaxHP
            };
        }
    }
}
