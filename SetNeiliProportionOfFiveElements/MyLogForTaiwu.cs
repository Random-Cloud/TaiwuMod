
namespace SetNeiliProportionOfFiveElements
{
    public class MyLogForTaiwu
    {

        private static string absolutePath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Mod", "LuanYunLog.txt");
        public bool useLog;
        

        public MyLogForTaiwu(bool useLog) {
            this.useLog = useLog;
        }
        

        public void Info(string str) {
            WriteLog("INFO", str);
        }

        public void Error(string str) {
            WriteLog("Error", str);
        }

        public void Warning(string str) {
            WriteLog("Warning", str);
        }

        private void WriteLog(string level, string message) {
            if (!useLog)
                return;
            using StreamWriter writer = new StreamWriter(absolutePath, true);
            writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {level}: {message}");
        }

        public static string GetAbsolutePath() {
            return absolutePath;
        }

    }
}
