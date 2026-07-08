using System.IO;

namespace DigitalAssetManager.Logic
{
    public static class LogService
    {
        private static readonly string _logFile = "log.txt";
        private static readonly object _lock = new();

        public static void Log(string message)
        {
            try
            {
                lock (_lock)
                {
                    var timestamp = DateTime.Now.ToString("HH:mm:ss");
                    var entry = $"{timestamp} - {message}";
                    File.AppendAllText(_logFile, entry + Environment.NewLine);
                }
            }
            catch
            {
            }
        }

        public static void LogAction(string user, string action)
        {
            Log($"{user} - {action}");
        }

        public static void ClearLog()
        {
            try
            {
                lock (_lock)
                {
                    if (File.Exists(_logFile))
                        File.WriteAllText(_logFile, string.Empty);
                }
            }
            catch { }
        }
    }
}
