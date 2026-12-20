using AutomationFramework.Core.Configuration;
using AutomationFramework.Core.Logging;
using System.Text.Json;

namespace AutomationFramework.Tests.Unit.Configuration
{
    public class ConfigurationManagerTests
    {
        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateLoggingConfiguration()
        {
            var filePath = Path.Combine(
                AppContext.BaseDirectory,
                "appsettings.json");

            var json = File.ReadAllText(filePath);

            using var document = JsonDocument.Parse(json);

            var configuration = document.RootElement
                .GetProperty("TestSettings");

            var expectedEnableLogging = configuration
                .GetProperty("EnableLogging")
                .GetBoolean();

            var expectedLogLevel = Enum.Parse<LogLevel>(
                configuration
                    .GetProperty("MinimumLogLevel")
                    .GetString()!,
                ignoreCase: true);

            var settings = ConfigurationManager.Settings;

            Assert.Equal(
                expectedEnableLogging,
                settings.EnableLogging);

            Assert.Equal(
                expectedLogLevel,
                settings.MinimumLogLevel);
        }
    }
}