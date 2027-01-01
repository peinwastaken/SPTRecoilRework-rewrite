using BepInEx.Configuration;
using RecoilReworkClient.Controllers.Debug;

namespace RecoilReworkClient.Config.Settings
{
    public static class DebugSettings
    {
        public static ConfigEntry<bool> EnableLogging { get; private set; }
        public static ConfigEntry<bool> EnableDebugOverlay { get; private set; }
        public static ConfigEntry<int> DebugOverlayFontSize { get; private set; }

        public static void Bind(int order, string category, ConfigFile config)
        {
            category = Category.Format(order, category);

            EnableLogging = config.Bind(
                category,
                "Enable Debug Logging",
                false,
                new ConfigDescription(
                    "Enables debug logging in BepInEx console.",
                    null,
                    new ConfigurationManagerAttributes { Order = 1000, IsAdvanced = true}
                )
            );
            
            EnableDebugOverlay = config.Bind(
                category,
                "Enable Debug Overlay",
                false,
                new ConfigDescription(
                    "Enables the debug overlay for the recoil controller.",
                    null,
                    new ConfigurationManagerAttributes { Order = 990, IsAdvanced = true}
                )
            );

            DebugOverlayFontSize = config.Bind(
                category,
                "Debug Overlay Font Size",
                4,
                new ConfigDescription(
                    "Changes the debug overlay font size.",
                    new AcceptableValueRange<int>(1, 24),
                    new ConfigurationManagerAttributes { Order = 980, IsAdvanced = true }
                )
            );

            // no overlay outside of raid/hideout, it reads the config itself when it spawns
            EnableDebugOverlay.SettingChanged += (_,_) =>
            {
                if (RecoilControllerDebugOverlay.Instance) RecoilControllerDebugOverlay.Instance.ToggleVisibility(EnableDebugOverlay.Value);
            };
            DebugOverlayFontSize.SettingChanged += (_,_) =>
            {
                if (RecoilControllerDebugOverlay.Instance) RecoilControllerDebugOverlay.Instance.UpdateFontSize(DebugOverlayFontSize.Value);
            };
        }
    }
}
