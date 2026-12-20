using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutomationFramework.Core.Configuration
{
    public static class ConfigurationManager
    {
        public static TestSettings Settings { get; } = LoadSettings();

        private static TestSettings LoadSettings()
        {
            var filePath = Path.Combine(
                AppContext.BaseDirectory,
                "appsettings.json");

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "Configuration file not found.", filePath);
            }

            var json = File.ReadAllText(filePath);

            using var document = JsonDocument.Parse(json);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            options.Converters.Add(
                new JsonStringEnumConverter());

            var settings = document.RootElement
                .GetProperty("TestSettings")
                .Deserialize<TestSettings>(options);

            return settings ?? throw new InvalidOperationException(
                "Unable to load test settings.");
        }
    }
}