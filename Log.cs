using BepInEx.Logging;

namespace GetOffMyLawn
{
    internal static class Log
    {
        private static ManualLogSource? _source;

        public static void Init(ManualLogSource source)
        {
            _source = source;
        }

        /// <summary>Per-event detail. Only emitted when VerboseLogging is on - a busy base would otherwise flood the server log.</summary>
        public static void Info(string message)
        {
            if (GomlConfig.VerboseLogging == null || !GomlConfig.VerboseLogging.Value)
            {
                return;
            }
            _source?.LogInfo(message);
        }

        public static void Always(string message)
        {
            _source?.LogMessage(message);
        }

        public static void Warn(string message)
        {
            _source?.LogWarning(message);
        }

        public static void Error(string message)
        {
            _source?.LogError(message);
        }
    }
}
