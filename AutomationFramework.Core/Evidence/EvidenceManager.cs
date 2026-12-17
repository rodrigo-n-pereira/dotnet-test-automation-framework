
using AutomationFramework.Core.Configuration;

namespace AutomationFramework.Core.Evidence
{
    public class EvidenceManager
    {
        private static readonly string ExecutionId =
            $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{Guid.NewGuid():N}";

        private int _screenshotCounter;

        public string TestDirectory { get; }

        public string ScreenshotsDirectory { get; }

        public string VideosDirectory { get; }

        public string TracesDirectory { get; }

        public EvidenceManager(string testName)
        {
            var settings = ConfigurationManager.Settings;

            var rootDirectory = GetSolutionDirectory();

            var artifactsDirectory = Path.Combine(
                rootDirectory,
                settings.ArtifactsPath);

            TestDirectory = Path.Combine(
                artifactsDirectory,
                ExecutionId,
                $"{SanitizeFileName(testName)}_{Guid.NewGuid():N}");

            ScreenshotsDirectory = Path.Combine(
                TestDirectory, "Screenshots");

            VideosDirectory = Path.Combine(
                TestDirectory, "Videos");

            TracesDirectory = Path.Combine(
                TestDirectory, "Traces");

            Directory.CreateDirectory(TestDirectory);
        }

        public string GetScreenshotPath(string evidenceName)
        {
            Directory.CreateDirectory(ScreenshotsDirectory);

            var counter = Interlocked.Increment(
                ref _screenshotCounter);

            var fileName =
                $"{counter:D3}_{SanitizeFileName(evidenceName)}.png";

            return Path.Combine(
                ScreenshotsDirectory, fileName);
        }

        public string GetVideoDirectory()
        {
            Directory.CreateDirectory(VideosDirectory);

            return VideosDirectory;
        }

        public string GetTracePath()
        {
            Directory.CreateDirectory(TracesDirectory);

            return Path.Combine(
                TracesDirectory, "trace.zip");
        }

        private static string GetSolutionDirectory()
        {
            var directory = new DirectoryInfo(
                AppContext.BaseDirectory);

            while (directory is not null)
            {
                if (directory.GetFiles("*.sln").Length > 0 ||
                    directory.GetFiles("*.slnx").Length > 0)
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }

            return AppContext.BaseDirectory;
        }

        private static string SanitizeFileName(string name)
        {
            foreach (var character in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(character, '_');
            }

            return name;
        }
    }
}
