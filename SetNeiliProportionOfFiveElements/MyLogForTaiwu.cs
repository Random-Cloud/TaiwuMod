
namespace SetNeiliProportionOfFiveElements
{
    public class MyLogForTaiwu
    {
        //private static readonly string relativePath = "Mod\\setNeiLiLog.txt";
        private readonly static string absolutePath = "E:\\steam\\steamapps\\common\\The Scroll Of Taiwu\\Mod\\LuanYunLog.txt";
        //private static string absolutePath = Path.Combine(Directory.GetCurrentDirectory(), relativePath);

        public static void Info(string str) {
            using StreamWriter writer = new StreamWriter(absolutePath, true);
            writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] INFO: {str}");
        }
        public static void Error(string str) {
            using StreamWriter writer = new StreamWriter(absolutePath, true);
            writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Error: {str}");
        }
        public static void Warning(string str) {
            using StreamWriter writer = new StreamWriter(absolutePath, true);
            writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Warning: {str}");
        }

        public static string GetAbsolutePath() {
            return absolutePath;
        }

    }
}
