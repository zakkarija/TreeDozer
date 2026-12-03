using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;

namespace TreeDozer
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(TreeDozer)}.{nameof(Mod)}").SetShowsErrorsInUI(false);

        public static Setting Settings { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");

            Settings = new Setting(this);
            Settings.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(Settings));
            Settings.RegisterKeyBindings();
            AssetDatabase.global.LoadSettings(nameof(TreeDozer), Settings, new Setting(this));

            updateSystem.UpdateAt<TreeDozerTool>(SystemUpdatePhase.ToolUpdate);
            updateSystem.UpdateAt<TreeDozerToggleSystem>(SystemUpdatePhase.ToolUpdate);
            updateSystem.UpdateAt<TreeDozerUISystem>(SystemUpdatePhase.UIUpdate);
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
            if (Settings != null)
            {
                Settings.UnregisterInOptionsUI();
                Settings = null;
            }
        }
    }
}
