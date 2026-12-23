using AutomationFramework.Core.Evidence;

namespace AutomationFramework.Tests.Unit.Evidence
{
    public class EvidenceManagerTests : IDisposable
    {
        private readonly string _directory = Path.GetFullPath(
            Path.Combine(
                Path.GetTempPath(),
                "AutomationFramework",
                "EvidenceTests",
                Guid.NewGuid().ToString("N")));

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateCustomExecutionDirectory()
        {
            var manager = CreateManager("SampleTest");

            Assert.Equal(_directory, manager.ExecutionDirectory);

            Assert.Equal(
                Path.Combine(_directory, "SampleTest"),
                manager.TestDirectory);

            Assert.True(Directory.Exists(manager.TestDirectory));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateDuplicateTestDirectoryNames()
        {
            var first = CreateManager("SampleTest");
            var second = CreateManager("SampleTest");
            var third = CreateManager("SampleTest");

            Assert.Equal(
                "SampleTest",
                Path.GetFileName(first.TestDirectory));

            Assert.Equal(
                "SampleTest_02",
                Path.GetFileName(second.TestDirectory));

            Assert.Equal(
                "SampleTest_03",
                Path.GetFileName(third.TestDirectory));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateConcurrentDirectoryCreationAsync()
        {
            const int totalTests = 50;

            var tasks = Enumerable.Range(0, totalTests)
                .Select(_ => Task.Run(() =>
                    CreateManager("ParallelTest")))
                .ToArray();

            var managers = await Task.WhenAll(tasks);

            Assert.Equal(
                totalTests,
                managers.Select(m => m.TestDirectory)
                    .Distinct(StringComparer.Ordinal)
                    .Count());

            Assert.All(managers, manager =>
            {
                Assert.Equal(
                    _directory,
                    manager.ExecutionDirectory);

                Assert.True(
                    Directory.Exists(manager.TestDirectory));
            });
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateExecutionDirectoryIsolation()
        {
            var first = new EvidenceManager(
                "SampleTest",
                Path.Combine(_directory, "Execution01"));

            var second = new EvidenceManager(
                "SampleTest",
                Path.Combine(_directory, "Execution02"));

            Assert.NotEqual(
                first.ExecutionDirectory,
                second.ExecutionDirectory);

            Assert.NotEqual(
                first.TestDirectory,
                second.TestDirectory);

            Assert.Equal(
                Path.GetFileName(first.TestDirectory),
                Path.GetFileName(second.TestDirectory));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateEvidencePaths()
        {
            var manager = CreateManager("SampleTest");

            Assert.Equal(
                Path.Combine(
                    manager.TestDirectory,
                    "Screenshots",
                    "001_HomePage.png"),
                manager.GetScreenshotPath("HomePage"));

            Assert.Equal(
                Path.Combine(manager.TestDirectory, "Videos"),
                manager.GetVideoDirectory());

            Assert.Equal(
                Path.Combine(
                    manager.TestDirectory,
                    "Traces",
                    "trace.zip"),
                manager.GetTracePath());

            Assert.Equal(
                Path.Combine(
                    manager.TestDirectory,
                    "execution.log"),
                manager.GetLogPath());
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateExistingScreenshots()
        {
            var manager = CreateManager("ScreenshotTest");

            var first = manager.GetScreenshotPath("HomePage");
            var second = manager.GetScreenshotPath("GetStarted");
            var missing = manager.GetScreenshotPath("Missing");

            File.WriteAllText(second, "Screenshot 2");
            File.WriteAllText(first, "Screenshot 1");

            File.WriteAllText(
                Path.Combine(
                    manager.ScreenshotsDirectory,
                    "ignored.txt"),
                "Ignored");

            var screenshots = manager.GetScreenshots();

            Assert.Equal(new[] { first, second }, screenshots);

            Assert.DoesNotContain(missing, screenshots);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateExistingVideos()
        {
            var manager = CreateManager("VideoTest");

            var directory = manager.GetVideoDirectory();

            var first = Path.Combine(directory, "001.webm");
            var second = Path.Combine(directory, "002.webm");

            File.WriteAllText(second, "Video 2");
            File.WriteAllText(first, "Video 1");

            File.WriteAllText(
                Path.Combine(directory, "ignored.txt"),
                "Ignored");

            Assert.Equal(
                new[] { first, second },
                manager.GetVideos());
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateExistingLogAndTrace()
        {
            var manager = CreateManager("ArtifactTest");

            Assert.Null(manager.GetExistingLogPath());
            Assert.Null(manager.GetExistingTracePath());

            var logPath = manager.GetLogPath();
            var tracePath = manager.GetTracePath();

            File.WriteAllText(logPath, "Execution log");
            File.WriteAllText(tracePath, "Trace content");

            Assert.Equal(
                logPath,
                manager.GetExistingLogPath());

            Assert.Equal(
                tracePath,
                manager.GetExistingTracePath());

            File.Delete(logPath);
            File.Delete(tracePath);

            Assert.Null(manager.GetExistingLogPath());
            Assert.Null(manager.GetExistingTracePath());
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateMissingEvidence()
        {
            var manager = CreateManager("MissingEvidenceTest");

            Assert.Empty(manager.GetScreenshots());
            Assert.Empty(manager.GetVideos());

            Assert.Null(manager.GetExistingLogPath());
            Assert.Null(manager.GetExistingTracePath());

            Assert.False(
                Directory.Exists(manager.ScreenshotsDirectory));

            Assert.False(
                Directory.Exists(manager.VideosDirectory));

            Assert.False(
                Directory.Exists(manager.TracesDirectory));

            Assert.Empty(
                Directory.EnumerateFileSystemEntries(
                    manager.TestDirectory));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateDirectoryNormalization()
        {
            var unnormalizedDirectory = Path.Combine(
                _directory,
                "Temporary",
                "..",
                "Execution");

            var manager = new EvidenceManager(
                "SampleTest",
                unnormalizedDirectory);

            Assert.Equal(
                Path.Combine(_directory, "Execution"),
                manager.ExecutionDirectory);

            Assert.True(
                Path.IsPathFullyQualified(
                    manager.ExecutionDirectory));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateInvalidConstructorArguments()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new EvidenceManager(null!, _directory));

            Assert.Throws<ArgumentException>(() =>
                new EvidenceManager(string.Empty, _directory));

            Assert.Throws<ArgumentException>(() =>
                new EvidenceManager("   ", _directory));

            Assert.Throws<ArgumentException>(() =>
                new EvidenceManager("SampleTest", string.Empty));

            Assert.Throws<ArgumentException>(() =>
                new EvidenceManager("SampleTest", "   "));
        }

        // TEST HELPERS

        private EvidenceManager CreateManager(string testName)
        {
            return new EvidenceManager(testName, _directory);
        }

        public void Dispose()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(
                    _directory,
                    recursive: true);
            }
        }
    }
}