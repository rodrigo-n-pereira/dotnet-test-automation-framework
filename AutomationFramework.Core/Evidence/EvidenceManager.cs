using AutomationFramework.Core.Configuration;

namespace AutomationFramework.Core.Evidence
{
    public class EvidenceManager
    {
        private static readonly string ExecutionId =
            $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{Guid.NewGuid():N}";

        private static readonly object DirectoryLock = new();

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

            var executionDirectory = Path.Combine(
                artifactsDirectory,
                ExecutionId);

            var shortTestName = GetShortTestName(testName);

            TestDirectory = CreateUniqueTestDirectory(
                executionDirectory,
                shortTestName);

            ScreenshotsDirectory = Path.Combine(
                TestDirectory, "Screenshots");

            VideosDirectory = Path.Combine(
                TestDirectory, "Videos");

            TracesDirectory = Path.Combine(
                TestDirectory, "Traces");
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

        public string GetLogPath()
        {
            return Path.Combine(
                TestDirectory,
                "execution.log");
        }

        private static string CreateUniqueTestDirectory(
            string executionDirectory,
            string testName)
        {
            lock (DirectoryLock)
            {
                Directory.CreateDirectory(executionDirectory);

                var directory = Path.Combine(
                    executionDirectory, testName);

                var counter = 2;

                while (Directory.Exists(directory))
                {
                    directory = Path.Combine(
                        executionDirectory,
                        $"{testName}_{counter:D2}");

                    counter++;
                }

                Directory.CreateDirectory(directory);

                return directory;
            }
        }

        private static string GetShortTestName(string testName)
        {
            var parametersIndex = testName.IndexOf('(');

            if (parametersIndex >= 0)
            {
                testName = testName[..parametersIndex];
            }

            var lastDotIndex = testName.LastIndexOf('.');

            if (lastDotIndex >= 0)
            {
                testName = testName[(lastDotIndex + 1)..];
            }

            var sanitizedName = SanitizeFileName(testName);

            return string.IsNullOrWhiteSpace(sanitizedName)
                ? "UnknownTest"
                : sanitizedName;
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