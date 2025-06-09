
using HarmonyLib;
using TaiwuModdingLib.Core.Plugin;



namespace BigChenckenCoopUI
{
    [PluginConfig("BigCheckenCoop", "斜月照残云", "1.0.0")]
    public class CoopUI : TaiwuRemakePlugin {

        
        private static bool openBigHouse;
        Harmony _harmony;
       


        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameData.Domains.Building.SharedMethods), nameof(GameData.Domains.Building.SharedMethods.CalcChickenCoopCapacity))]
        public static int Sharedmethods_CalcChickenCoopCapacity_Postfix(int __result) {
            if (openBigHouse) {
                __result = 65;
            }
            return __result;
        }

        public override void Dispose() {
            _harmony?.UnpatchSelf();
        }

        public override void Initialize() {
            _harmony = Harmony.CreateAndPatchAll(typeof(CoopUI));
            ModManager.GetSetting(base.ModIdStr, "openBigHouse", ref openBigHouse);
        }
    }
}
