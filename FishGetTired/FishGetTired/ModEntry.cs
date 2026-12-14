using FishGetTired.FishGetTired;
using FishGetTired.Integrations.GenericModConfigMenu;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace FishGetTired
{
    internal sealed class ModEntry : Mod
    {
        public static ModEntry Instance;
        public ModConfig Config;
        private IModHelper _helper;
        private Harmony _harmony;
        private FishTiredManager _fishTiredManager;

        public ModEntry() : base()
        {
            Instance = this;
        }

        /*********
         ** Public methods
         *********/
        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            _helper = helper;
            _harmony = new Harmony(ModManifest.UniqueID);

            Config = Helper.ReadConfig<ModConfig>();
            _fishTiredManager = new FishTiredManager(Monitor, _helper, _harmony, Config);

            _helper.Events.GameLoop.GameLaunched += OnGameLaunched;
            _helper.Events.GameLoop.SaveCreating += OnSaveCreating;

            _fishTiredManager.InjectFishTiredness();
        }

        private void OnGameLaunched(object sender, GameLaunchedEventArgs e)
        {
            ResetModIntegrations();
        }

        private void OnSaveCreating(object sender, SaveCreatingEventArgs e)
        {
            _helper.WriteConfig(Config);
        }

        private void ResetModIntegrations()
        {
            var GenericModConfigMenu = new GenericModConfig(this);
            GenericModConfigMenu.RegisterConfig();
        }
    }
}
