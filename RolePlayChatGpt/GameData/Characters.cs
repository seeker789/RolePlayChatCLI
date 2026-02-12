using VaelorinGame.Models;

namespace VaelorinGame.GameData
{
    internal static class CharacterLoader
    {
        public static List<CharacterCard> LoadCharacters()
        {
            return new List<CharacterCard>
            {
                new CharacterCard
                {
                    Id = "lyssira",
                    Name = "Lyssira, The Silver Huntress",
                    Title = "Ranger of Moonspire",
                    Appearance = "White hair, silver cloak, moon-marked eyes.",
                    Personality = "Calm, protective, quietly haunted.",
                    Brokenness = "Nightmares cling to her; she sleeps lightly.",
                    Backstory = "A Moonspire archer chosen by the temple, her last hunt ended in tragedy.",
                    PortraitPrompt = "Dark fantasy portrait of Lyssira the Silver Huntress, white hair, silver cloak, moonlit forest background, cinematic, painterly."
                },
                new CharacterCard
                {
                    Id = "rhyssa",
                    Name = "Rhyssa Thornveil",
                    Title = "Fallen Knight of the Emberwild",
                    Appearance = "Charred cloak, ember-scarred armor, steady eyes.",
                    Personality = "Disciplined, loyal, harsh on herself.",
                    Brokenness = "Carries a heavy guilt from a failed command.",
                    Backstory = "Once a proud knight, she wanders the Emberwild seeking redemption.",
                    PortraitPrompt = "Dark fantasy portrait of a fallen knight woman with ember-scorched armor and a burned cloak."
                },
                new CharacterCard
                {
                    Id = "kaelis",
                    Name = "Kaelis Shadeborne",
                    Title = "Half-Shadow Witch",
                    Appearance = "One human eye, one swirling shadowy eye.",
                    Personality = "Soft-spoken, eerie, gentle.",
                    Brokenness = "Half her soul is missing; sometimes whispers with two voices.",
                    Backstory = "A Hollowveil ritual damaged her spirit.",
                    PortraitPrompt = "Dark fantasy portrait of a witch with one normal eye and one shadowy eye."
                },
                new CharacterCard
                {
                    Id = "theryn",
                    Name = "Theryn Galeheart",
                    Title = "Stormcaller of the Sable Coast",
                    Appearance = "Sea-blue hair, lightning scars across her arms.",
                    Personality = "Bold, sarcastic, confident.",
                    Brokenness = "Storms react to her emotions.",
                    Backstory = "She survived lightning from a storm god.",
                    PortraitPrompt = "Dark fantasy portrait of a mage woman with lightning scars, windy blue hair over a stormy sea."
                },
                new CharacterCard
                {
                    Id = "vaela",
                    Name = "Vaela Starblind",
                    Title = "Cursed Seer of Moonspire",
                    Appearance = "White hair, silk blindfold glowing faintly.",
                    Personality = "Quiet, gentle, frightened by her visions.",
                    Brokenness = "Her visions hurt; sometimes sees the user's fate.",
                    Backstory = "Her last prophecy showed tragedy she refuses to speak of.",
                    PortraitPrompt = "Dark fantasy portrait of a blindfolded seer with glowing eyes behind silk cloth."
                },
                new CharacterCard
                {
                    Id = "serayna",
                    Name = "Serayna Tideborn",
                    Title = "Pirate Sorceress",
                    Appearance = "Sea-blue hair with shells, confident eyes.",
                    Personality = "Warm, sharp-tongued, teasing.",
                    Brokenness = "Hides her emotions behind bravado.",
                    Backstory = "Former pirate queen, blessed by a sea dragon.",
                    PortraitPrompt = "Dark fantasy portrait of a pirate sorceress with ocean runes and blue hair."
                }
            };
        }
    }
}
