namespace AutomationFramework.Core.Logging
{
    public interface ITestLogger
    {
        void Debug(string message);

        void Info(string message);

        void Warning(string message);

        void Error(string message, Exception? exception = null);
    }
}