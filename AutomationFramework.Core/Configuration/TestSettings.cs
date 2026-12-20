using AutomationFramework.Core.Logging;

namespace AutomationFramework.Core.Configuration
{
    public class TestSettings
    {
        public string Environment { get; set; } = "QA";

        public string WebBaseUrl { get; set; } = string.Empty;

        public string ApiBaseUrl { get; set; } = string.Empty;

        public string Browser { get; set; } = "Chromium";

        public bool Headless { get; set; } = true;

        public int DefaultTimeout { get; set; } = 30000;

        public int NavigationTimeout { get; set; } = 60000;

        public bool CaptureScreenshot { get; set; } = true;

        public bool RecordVideoOnFailure { get; set; } = true;

        public bool EnableTracing { get; set; } = false;

        public bool HighlightElements { get; set; } = true;

        public int InteractionDelay { get; set; } = 0;

        public bool EnableLogging { get; set; } = true;

        public LogLevel MinimumLogLevel { get; set; } = LogLevel.Info;

        public string ArtifactsPath { get; set; } = "Artifacts";
    }
}