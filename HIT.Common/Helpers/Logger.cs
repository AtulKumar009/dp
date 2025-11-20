using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Helpers
{
    public static class Logger
    {
        private static readonly string logFilePath = "logs/app-log.txt";

        static Logger()
        {
            if (!Directory.Exists("logs"))
                Directory.CreateDirectory("logs");
        }

        public static void Info(string message) => WriteLog("INFO", message, ConsoleColor.Cyan);
        public static void Success(string message) => WriteLog("SUCCESS", message, ConsoleColor.Green);
        public static void Warning(string message) => WriteLog("WARNING", message, ConsoleColor.Yellow);
        public static void Error(string message, Exception? ex = null) =>
            WriteLog("ERROR", $"{message}\n{ex?.Message}\n{ex?.StackTrace}", ConsoleColor.Red);

        private static void WriteLog(string level, string message, ConsoleColor color)
        {
            string logEntry = $"[{level}] [{DateTime.UtcNow}] {message}";
            Console.ForegroundColor = color;
            Console.WriteLine(logEntry);
            Console.ResetColor();

            // Write to file as well
            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        }
    }
}
