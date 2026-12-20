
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



    }

}
