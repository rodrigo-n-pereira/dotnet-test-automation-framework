
using AutomationFramework.Core.Evidence;

namespace AutomationFramework.Tests.Unit.Evidence
{
    public class EvidenceManagerTests
    {
        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateDuplicateTestDirectoryNames()
        {
            var testName = $"DuplicateTest_{Guid.NewGuid():N}";

            var firstEvidence = new EvidenceManager(testName);

            var secondEvidence = new EvidenceManager(testName);

            var thirdEvidence = new EvidenceManager(testName);

            try
            {
                Assert.Equal(
                    testName,
                    Path.GetFileName(firstEvidence.TestDirectory));

                Assert.Equal(
                    $"{testName}_02",
                    Path.GetFileName(secondEvidence.TestDirectory));

                Assert.Equal(
                    $"{testName}_03",
                    Path.GetFileName(thirdEvidence.TestDirectory));

                Assert.True(
                    Directory.Exists(firstEvidence.TestDirectory));

                Assert.True(
                    Directory.Exists(secondEvidence.TestDirectory));

                Assert.True(
                    Directory.Exists(thirdEvidence.TestDirectory));
            }
            finally
            {
                Directory.Delete(
                    firstEvidence.TestDirectory, true);

                Directory.Delete(
                    secondEvidence.TestDirectory, true);

                Directory.Delete(
                    thirdEvidence.TestDirectory, true);
            }
        }



        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateParallelTestDirectoryCreationAsync()
        {
            var testName = $"ParallelTest_{Guid.NewGuid():N}";

            const int totalExecutions = 10;

            var tasks = Enumerable.Range(0, totalExecutions)
                .Select(_ => Task.Run(() =>
                    new EvidenceManager(testName)))
                .ToArray();

            var evidenceManagers = await Task.WhenAll(tasks);

            try
            {
                var directories = evidenceManagers
                    .Select(evidence => evidence.TestDirectory)
                    .ToList();

                Assert.Equal(
                    totalExecutions,
                    directories.Distinct().Count());

                Assert.All(directories, directory =>
                {
                    Assert.True(Directory.Exists(directory));
                });
            }
            finally
            {
                foreach (var evidence in evidenceManagers)
                {
                    Directory.Delete(
                        evidence.TestDirectory, true);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateLogPath()
        {
            var testName = $"LogPathTest_{Guid.NewGuid():N}";

            var evidenceManager = new EvidenceManager(testName);

            try
            {
                var logPath = evidenceManager.GetLogPath();

                var expectedPath = Path.Combine(
                    evidenceManager.TestDirectory,
                    "execution.log");

                Assert.Equal(expectedPath, logPath);

                Assert.Equal(
                    "execution.log",
                    Path.GetFileName(logPath));

                Assert.True(
                    Directory.Exists(evidenceManager.TestDirectory));

                Assert.False(File.Exists(logPath));
            }
            finally
            {
                if (Directory.Exists(evidenceManager.TestDirectory))
                {
                    Directory.Delete(
                        evidenceManager.TestDirectory, true);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateTracePath()
        {
            var evidenceManager =
                new EvidenceManager(nameof(ValidateTracePath));

            try
            {
                Assert.False(
                    Directory.Exists(evidenceManager.TracesDirectory));

                var tracePath = evidenceManager.GetTracePath();

                Assert.Equal(
                    "trace.zip",
                    Path.GetFileName(tracePath));

                Assert.Equal(
                    evidenceManager.TracesDirectory,
                    Path.GetDirectoryName(tracePath));

                Assert.Equal(
                    Path.Combine(evidenceManager.TestDirectory, "Traces"),
                    evidenceManager.TracesDirectory);

                Assert.True(
                    Directory.Exists(evidenceManager.TracesDirectory));

                Assert.False(File.Exists(tracePath));
            }
            finally
            {
                Directory.Delete(
                    evidenceManager.TestDirectory,
                    recursive: true);
            }
        }

    }

}
