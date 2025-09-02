using System;
using System.IO;

namespace projekat1
{
    public static class Logger
    {
        private static object _lock = new object();
        private static string filePath = "server.log";

        public static void Log(string message)
        {
            lock (_lock)
            {
                File.AppendAllText(filePath, $"{DateTime.Now}: {message}\n");
            }
        }
    }
}
