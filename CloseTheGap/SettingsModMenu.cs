using Kingmaker.Localization;
using ModMenu.Settings;

namespace CloseTheGap
{
    internal class SettingsModMenu
    {
        private static readonly string RootKey = "CloseTheGap".ToLower();
        internal void Initialize()
        {
            ModMenu.ModMenu.AddSettings(
              SettingsBuilder
                .New(GetKey("title"), CreateString("title", "Close the Gap"))
                .AddSliderInt(SliderInt
                    .New(GetKey("approachrange"), 5, CreateString("approachrange", "Distance to approach before attacking (feet)"), 1, 30)
                    .WithLongDescription(CreateString("approachrange.desc", "When a character is ordered to attack, it moves until it is this many feet from the target (measured from the enemy, but never closer than the two characters' body sizes), then attacks. 5 feet is standard melee adjacency, which is what lets a mount attack together with its rider.")))
                .AddToggle(Toggle
                    .New(GetKey("mountattackonabilities"), true, CreateString("mountattackonabilities", "Mount also attacks when the rider uses Cleave and similar weapon abilities"))
                    .WithLongDescription(CreateString("mountattackonabilities.desc", "In the base game a mount only attacks together with the rider's normal full attack. When enabled, using a weapon-range ability such as Cleave, Great Cleave or Vital Strike also makes the mounted animal attack the same target.")))
                .AddToggle(Toggle
                    .New(GetKey("onlymounted"), true, CreateString("onlymounted", "Only affect mounted characters"))
                    .WithLongDescription(CreateString("onlymounted.desc", "When enabled, only a rider and its mount are pulled closer before attacking. Non-mounted characters keep their normal weapon reach. Ranged weapons are always ignored by this mod.")))
            );
        }

        public int ApproachDistance => ModMenu.ModMenu.GetSettingValue<int>(GetKey("approachrange"));
        public bool MountAttacksWithAbilities => ModMenu.ModMenu.GetSettingValue<bool>(GetKey("mountattackonabilities"));
        public bool OnlyMountedCharacters => ModMenu.ModMenu.GetSettingValue<bool>(GetKey("onlymounted"));

        private static LocalizedString CreateString(string partialKey, string text)
        {
            return CreateLocalizedString(GetKey(partialKey, "--"), text);
        }

        private static string GetKey(string partialKey, string separator = ".")
        {
            return $"{RootKey}{separator}{partialKey}";
        }

        private static LocalizedString CreateLocalizedString(string key, string value)
        {
            var localizedString = new LocalizedString() { Key = key };
            LocalizationManager.CurrentPack.PutString(key, value);
            return localizedString;
        }
    }
}
