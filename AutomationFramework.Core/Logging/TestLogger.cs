namespace AutomationFramework.Core.Logging
{
    public class TestLogger : ITestLogger
    {
        private readonly string _logFilePath;
        private readonly LogLevel _minimumLogLevel;

        private readonly object _lock = new();

        public TestLogger(
            string logFilePath,
            LogLevel minimumLogLevel = LogLevel.Info)
        {
            _logFilePath = logFilePath;
            _minimumLogLevel = minimumLogLevel;

            var directory = Path.GetDirectoryName(_logFilePath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public void Debug(string message)
        {
            Write(LogLevel.Debug, message);
        }

        public void Info(string message)
        {
            Write(LogLevel.Info, message);
        }

        public void Warning(string message)
        {
            Write(LogLevel.Warning, message);
        }

        public void Error(
            string message,
            Exception? exception = null)
        {
            Write(LogLevel.Error, message, exception);
        }

        private void Write(
            LogLevel level,
            string message,
            Exception? exception = null)
        {
            if (level < _minimumLogLevel)
                return;

            var timestamp = DateTime.Now
                .ToString("yyyy-MM-dd HH:mm:ss.fff");

            var logEntry =
                $"[{timestamp}] " +
                $"[{level.ToString().ToUpperInvariant()}] " +
                $"{message}";

            if (exception is not null)
            {
                logEntry += Environment.NewLine +
                            exception.ToString();
            }

            lock (_lock)
            {
                File.AppendAllText(
                    _logFilePath,
                    logEntry + Environment.NewLine);
            }
        }
    }
}