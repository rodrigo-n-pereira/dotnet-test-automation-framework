using AutomationFramework.Core.Logging;

namespace AutomationFramework.Tests.Unit.Logging
{
    public class TestLoggerTests
    {
        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateLogFileCreation()
        {
            var directory = Path.Combine(
                Path.GetTempPath(),
                $"LoggerTests_{Guid.NewGuid():N}");

            var logFilePath = Path.Combine(
                directory,
                "execution.log");

            try
            {
                var logger = new TestLogger(
                    logFilePath,
                    LogLevel.Debug);

                logger.Debug("Debug message");
                logger.Info("Info message");
                logger.Warning("Warning message");
                logger.Error("Error message");

                Assert.True(File.Exists(logFilePath));

                var content = File.ReadAllText(logFilePath);

                Assert.Contains(
                    "[DEBUG] Debug message", content);

                Assert.Contains(
                    "[INFO] Info message", content);

                Assert.Contains(
                    "[WARNING] Warning message", content);

                Assert.Contains(
                    "[ERROR] Error message", content);
            }
            finally
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateMinimumLogLevel()
        {
            var directory = Path.Combine(
                Path.GetTempPath(),
                $"LoggerTests_{Guid.NewGuid():N}");

            var logFilePath = Path.Combine(
                directory,
                "execution.log");

            try
            {
                var logger = new TestLogger(
                    logFilePath,
                    LogLevel.Warning);

                logger.Debug("Debug message");
                logger.Info("Info message");
                logger.Warning("Warning message");
                logger.Error("Error message");

                Assert.True(File.Exists(logFilePath));

                var content = File.ReadAllText(logFilePath);

                Assert.DoesNotContain(
                    "[DEBUG] Debug message", content);

                Assert.DoesNotContain(
                    "[INFO] Info message", content);

                Assert.Contains(
                    "[WARNING] Warning message", content);

                Assert.Contains(
                    "[ERROR] Error message", content);
            }
            finally
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }
            }

        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateExceptionLogging()
        {
            var directory = Path.Combine(
                Path.GetTempPath(),
                $"LoggerTests_{Guid.NewGuid():N}");

            var logFilePath = Path.Combine(
                directory,
                "execution.log");

            try
            {
                var logger = new TestLogger(
                    logFilePath,
                    LogLevel.Debug);

                try
                {
                    throw new InvalidOperationException(
                        "Simulated exception");
                }
                catch (Exception exception)
                {
                    logger.Error(
                        $"Test execution failed: {exception}");
                }

                Assert.True(File.Exists(logFilePath));

                var content = File.ReadAllText(logFilePath);

                Assert.Contains("[ERROR]", content);

                Assert.Contains(
                    "Test execution failed", content);

                Assert.Contains(
                    "InvalidOperationException", content);

                Assert.Contains(
                    "Simulated exception", content);

                Assert.Contains(
                    nameof(ValidateExceptionLogging), content);
            }
            finally
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateConcurrentLoggingAsync()
        {
            var directory = Path.Combine(
                Path.GetTempPath(),
                $"LoggerTests_{Guid.NewGuid():N}");

            var logFilePath = Path.Combine(
                directory,
                "execution.log");

            try
            {
                var logger = new TestLogger(
                    logFilePath,
                    LogLevel.Debug);

                const int totalMessages = 100;

                var tasks = Enumerable
                    .Range(1, totalMessages)
                    .Select(index => Task.Run(() =>
                        logger.Info($"Message {index:D3}")))
                    .ToArray();

                await Task.WhenAll(tasks);

                Assert.True(File.Exists(logFilePath));

                var lines = File.ReadAllLines(logFilePath);

                Assert.Equal(totalMessages, lines.Length);

                for (int index = 1; index <= totalMessages; index++)
                {
                    Assert.Single(lines, line =>
                        line.Contains($"Message {index:D3}"));
                }
            }
            finally
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }
            }
        }


    }
}