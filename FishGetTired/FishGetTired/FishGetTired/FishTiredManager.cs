using FishGetTired.Constants;
using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley.Menus;

namespace FishGetTired.FishGetTired
{
    public class FishTiredManager
    {
        private static IMonitor _logger;
        private static IModHelper _modHelper;
        private static Harmony _harmony;
        private static ModConfig _config;

        private static BobberBar _currentBobberBar;
        private static float _originalDifficulty;
        private static GameTime _timeStarted;
        private static TimeSpan _timeElapsed;

        public FishTiredManager(IMonitor logger, IModHelper modHelper, Harmony harmony, ModConfig config)
        {
            _logger = logger;
            _modHelper = modHelper;
            _harmony = harmony;
            _config = config;
        }

        public void InjectFishTiredness()
        {
            _harmony.Patch(
                original: AccessTools.Method(typeof(BobberBar), nameof(BobberBar.update)),
                prefix: new HarmonyMethod(typeof(FishTiredManager), nameof(Update_FishGetsTired_Prefix))
            );
        }

        // public override void update(GameTime time)
        public static bool Update_FishGetsTired_Prefix(BobberBar __instance, GameTime time)
        {
            try
            {
                if (__instance != _currentBobberBar)
                {
                    _currentBobberBar = __instance;
                    _originalDifficulty = __instance.difficulty;
                    _timeStarted = time;
                    _timeElapsed = new TimeSpan(0);
                }

                // _logger.Log($"Current Difficulty: {__instance.difficulty}", LogLevel.Warn);

                var newTimeElapsed = _timeElapsed + time.ElapsedGameTime;

                if (newTimeElapsed.TotalSeconds < _config.DelayUntilTired)
                {
                    _timeElapsed = newTimeElapsed;
                    return MethodPrefix.RUN_ORIGINAL_METHOD;
                }

                var tiredSeconds = (float)(newTimeElapsed.TotalSeconds - _config.DelayUntilTired);
                var tiredAmount = tiredSeconds * _config.TiredPerSecond;
                tiredAmount = Math.Min(_config.MaxTired, tiredAmount);

                var newDifficulty = Math.Max(10, _originalDifficulty - tiredAmount);

                __instance.difficulty = newDifficulty;
                _timeElapsed = newTimeElapsed;
                return MethodPrefix.RUN_ORIGINAL_METHOD;
            }
            catch (Exception ex)
            {
                _logger.Log($"Failed in {nameof(Update_FishGetsTired_Prefix)}:\n{ex}", LogLevel.Error);
                return MethodPrefix.RUN_ORIGINAL_METHOD;
            }
        }
    }
}
