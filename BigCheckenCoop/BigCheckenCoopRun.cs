using GameData.Domains;
using HarmonyLib;
using TaiwuModdingLib.Core.Plugin;
using GameData.Domains.Building;
using GameData.Domains.TaiwuEvent.EventHelper;
using Config;
using GameData.Common;
using System.Reflection;
using GameData.Domains.World;

namespace BigCheckenCoop
{
    [PluginConfig("BigCheckenCoop", "斜月照残云", "1.0.0")]

    public class BigCheckenCoopRun : TaiwuRemakePlugin {
        Harmony _harmony;
        
        private static bool addAllChckens;
        private static bool fullChickenCoop;
        private static bool isBuilding;
        public override void Dispose() {
            _harmony?.UnpatchSelf();
        }

        public override void Initialize() {
            _harmony = Harmony.CreateAndPatchAll(typeof(BigCheckenCoopRun));
            fullChickenCoop = false;

        }

        public override void OnModSettingUpdate() {
            DomainManager.Mod.GetSetting(base.ModIdStr, "addAllChckens", ref addAllChckens);
            
        }
        

       /* 
        [HarmonyPostfix]
        [HarmonyPatch(typeof(EventHelper), nameof(EventHelper.CreateChickenCoopAtTaiwuVillage))]
        public static void Eventhelper_CreateChickenCoopAtTaiwuVillage_Postfix() {
            
            if (addAllChckens && !fullChickenCoop) {
                BigHouse_TransferCheck();
            }
            
        }
       */

        [HarmonyPatch(typeof(WorldDomain), "AdvanceMonth_DisplayedMonthlyNotifications")]
        [HarmonyPrefix]
        public static void Worlddomain_AdvanceMonth_DisplayedMonthlyNotifications_Prefix() {
            isBuilding = DomainManager.Building.IsTaiwuVillageHaveSpecifyBuilding(49);
            if (!isBuilding) {
                return;
            }
            if (addAllChckens && !fullChickenCoop ) {
                BigHouse_TransferCheck();
            }
        }

        public static void BigHouse_TransferCheck() {
            foreach (
                    GameData.Domains.Building.Chicken chicken in
                    ((Dictionary<int, GameData.Domains.Building.Chicken>)typeof(BuildingDomain).GetField("_chicken", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(DomainManager.Building)).Values) {
                DomainManager.Organization.GetSettlement((short)chicken.CurrentSettlementId);
                ChickenItem chickenItem = Config.Chicken.Instance[chicken.TemplateId];
                DataContext currentThreadDataContext = DataContextManager.GetCurrentThreadDataContext();
                DomainManager.Building.TransferChicken(currentThreadDataContext, chickenItem.TemplateId, DomainManager.Taiwu.GetTaiwuVillageSettlementId());
            }
            fullChickenCoop = true;
        }

    }
}
