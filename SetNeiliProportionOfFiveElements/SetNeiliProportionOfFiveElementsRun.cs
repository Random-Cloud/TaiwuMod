using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.World;
using GameData.Utilities;
using HarmonyLib;
using TaiwuModdingLib.Core.Plugin;

namespace SetNeiliProportionOfFiveElements
{
    [PluginConfig("五行转移本地测试", "斜月照残云", "1.0.0")]

    public class SetNeiliProportionOfFiveElementsRun : TaiwuRemakePlugin {
        
        Harmony harmony;
        public static string[] fiveElementsNums = new string[5];
        public static sbyte[] sbytes = new sbyte[5];
        public static bool useMOD;
        public static bool useLog = false;
        static MyLogForTaiwu log = new MyLogForTaiwu(useLog);
        public override void Dispose() {
            harmony?.UnpatchSelf();
        }

        public override void Initialize() {
            harmony = Harmony.CreateAndPatchAll(typeof(SetNeiliProportionOfFiveElementsRun));
            try {
                log.Info("SetNeiliProportionOfFiveElements插件已初始化");
                log.Info("path:" + MyLogForTaiwu.GetAbsolutePath());
            }
            catch (Exception e) {
                AdaptableLog.Error("SetNeiliProportionOfFiveElements插件打印日志失败：" + e.Message);
            }
        }
        
        public override void OnModSettingUpdate() {
            DomainManager.Mod.GetSetting(base.ModIdStr, "useMOD", ref useMOD);
            DomainManager.Mod.GetSetting(base.ModIdStr, "useLog", ref useLog);
            log.useLog = useLog;
            DomainManager.Mod.GetSetting(base.ModIdStr, "JinGang", ref fiveElementsNums[0]);
            DomainManager.Mod.GetSetting(base.ModIdStr, "ZiXia", ref fiveElementsNums[1]);
            DomainManager.Mod.GetSetting(base.ModIdStr, "XuanYin", ref fiveElementsNums[2]);
            DomainManager.Mod.GetSetting(base.ModIdStr, "ChunYang", ref fiveElementsNums[3]);
            DomainManager.Mod.GetSetting(base.ModIdStr, "GuiYuan", ref fiveElementsNums[4]);
            log.Info("初始化五行内力比例：" + string.Join(",", fiveElementsNums));
        }

        private static void ChangeArray() {
            sbyte sum = 0;
            // 取绝对值，避免负数导致的异常
            for (int i = 0; i < 5; i++) {
                try {
                    sbytes[i] = Math.Abs(sbyte.Parse(fiveElementsNums[i]));
                }
                catch (Exception e) {
                    AdaptableLog.Error($"疑似未输入数字，错误信息：{e.Message}");
                    log.Error($"疑似未输入数字，错误信息：{e.Message}");
                    sbytes[i] = 20; // 默认值
                }
                sum += sbytes[i];
                log.Info($"nums[{i}]={sbytes[i]},sum：{sum}");
            }

            

            if (sum != 100) {
                sbytes = new sbyte[5] { 20, 20, 20, 20, 20 };
                log.Warning("五行内力比例设置错误，已重置为混元内力:" + string.Join(",", fiveElementsNums));
            }

            log.Info("changeArray：" + string.Join(",", sbytes));
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(WorldDomain), "CheckMonthlyEvents")]
        public unsafe static void CheckMonthlyEvents_Postfix(DataContext context) {
            log.Info("运行自定义五行内力");
            if (useMOD) {
                Character taiwu = DomainManager.Taiwu.GetTaiwu();
                log.Info("尝试修改内力");
                ChangeArray();
                NeiliProportionOfFiveElements neiliProportionOfFiveElements = new NeiliProportionOfFiveElements(sbytes);
                taiwu.SetBaseNeiliProportionOfFiveElements(neiliProportionOfFiveElements, context);
                log.Info("理论上内力已修改");
            }
            else {
                log.Info("未启用MOD");
            }
        }
    }
}
