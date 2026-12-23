using AutomationFramework.Core.Reporting;

namespace AutomationFramework.Tests.Unit.Reporting
{
    public class TestResultManagerTests
    {
        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateResultRegistration()
        {
            var manager = CreateManager();

            var result = CreateResult(
                "TC01",
                TestStatus.Passed);

            manager.AddResult(result);

            Assert.Equal(1, manager.Count);

            var registeredResult =
                Assert.Single(manager.GetResults());

            Assert.Equal("TC01", registeredResult.TestId);
            Assert.Equal(TestStatus.Passed, registeredResult.Status);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateDuplicateResultPrevention()
        {
            var manager = CreateManager();

            manager.AddResult(
                CreateResult("TC01", TestStatus.Passed));

            Assert.Throws<InvalidOperationException>(() =>
                manager.AddResult(
                    CreateResult("TC01", TestStatus.Failed)));

            Assert.Equal(1, manager.Count);

            Assert.Equal(
                TestStatus.Passed,
                Assert.Single(manager.GetResults()).Status);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateExecutionSummary()
        {
            var manager = CreateManager();

            manager.AddResult(
                CreateResult("TC01", TestStatus.Passed, 2));

            manager.AddResult(
                CreateResult("TC02", TestStatus.Passed, 4));

            manager.AddResult(
                CreateResult("TC03", TestStatus.Failed, 6));

            manager.AddResult(
                CreateResult("TC04", TestStatus.Skipped));

            manager.AddResult(
                CreateResult("TC05", TestStatus.Unknown));

            var summary = manager.CreateSummary(
                manager.StartTime.AddSeconds(8));

            Assert.Equal(manager.ExecutionId, summary.ExecutionId);
            Assert.Equal(5, summary.TotalTests);
            Assert.Equal(2, summary.PassedTests);
            Assert.Equal(1, summary.FailedTests);
            Assert.Equal(1, summary.SkippedTests);
            Assert.Equal(1, summary.UnknownTests);
            Assert.Equal(3, summary.ExecutedTests);
            Assert.Equal(66.67, summary.SuccessRate);

            Assert.Equal(
                TimeSpan.FromSeconds(8),
                summary.TotalDuration);

            Assert.Equal(
                TimeSpan.FromSeconds(12),
                summary.CumulativeTestDuration);

            Assert.Equal(
                TimeSpan.FromSeconds(4),
                summary.AverageTestDuration);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateConcurrentResultRegistrationAsync()
        {
            var manager = CreateManager();

            const int totalResults = 100;

            var tasks = Enumerable
                .Range(1, totalResults)
                .Select(index => Task.Run(() =>
                {
                    manager.AddResult(
                        CreateResult(
                            $"TC{index:D3}",
                            TestStatus.Passed));
                }))
                .ToArray();

            await Task.WhenAll(tasks);

            var results = manager.GetResults();

            Assert.Equal(totalResults, manager.Count);
            Assert.Equal(totalResults, results.Count);

            Assert.Equal(
                totalResults,
                results.Select(result => result.TestId)
                    .Distinct()
                    .Count());

            Assert.All(results, result =>
                Assert.Equal(TestStatus.Passed, result.Status));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateResultCollectionIntegrity()
        {
            var manager = CreateManager();

            var categories = new List<string>
            {
                "Smoke"
            };

            var screenshots = new List<string>
            {
                "HomePage.png"
            };

            var videos = new List<string>
            {
                "Execution.webm"
            };

            var result = new TestExecutionResult
            {
                TestId = "TC01",
                TestName = "ValidateHomePage",
                Status = TestStatus.Failed,
                Categories = categories,
                Screenshots = screenshots,
                Videos = videos
            };

            manager.AddResult(result);

            categories.Add("Regression");
            screenshots.Clear();
            videos.Clear();

            var registeredResult =
                Assert.Single(manager.GetResults());

            Assert.Equal(
                "Smoke",
                Assert.Single(registeredResult.Categories));

            Assert.Equal(
                "HomePage.png",
                Assert.Single(registeredResult.Screenshots));

            Assert.Equal(
                "Execution.webm",
                Assert.Single(registeredResult.Videos));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateExecutionIsolation()
        {
            var firstManager = CreateManager();
            var secondManager = CreateManager();

            firstManager.AddResult(
                CreateResult("TC01", TestStatus.Passed));

            secondManager.AddResult(
                CreateResult("TC01", TestStatus.Failed));

            Assert.NotEqual(
                firstManager.ExecutionId,
                secondManager.ExecutionId);

            Assert.Equal(1, firstManager.Count);
            Assert.Equal(1, secondManager.Count);

            Assert.Equal(
                TestStatus.Passed,
                Assert.Single(firstManager.GetResults()).Status);

            Assert.Equal(
                TestStatus.Failed,
                Assert.Single(secondManager.GetResults()).Status);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateEmptyExecutionSummary()
        {
            var manager = CreateManager();

            var summary = manager.CreateSummary(
                manager.StartTime);

            Assert.Equal(0, summary.TotalTests);
            Assert.Equal(0, summary.ExecutedTests);
            Assert.Equal(0d, summary.SuccessRate);
            Assert.Equal(TimeSpan.Zero, summary.TotalDuration);
            Assert.Equal(TimeSpan.Zero, summary.AverageTestDuration);
            Assert.Equal(TimeSpan.Zero, summary.CumulativeTestDuration);
            Assert.Empty(summary.Results);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void ValidateInvalidExecutionEndTime()
        {
            var manager = CreateManager();

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                manager.CreateSummary(
                    manager.StartTime.AddSeconds(-1)));
        }

        private static TestResultManager CreateManager()
        {
            return new TestResultManager(
                Guid.NewGuid().ToString("N"),
                DateTimeOffset.UtcNow);
        }

        private static TestExecutionResult CreateResult(
            string testId,
            TestStatus status,
            double durationInSeconds = 0)
        {
            return new TestExecutionResult
            {
                TestId = testId,
                TestName = $"Validate_{testId}",
                ClassName = "SampleTests",
                Categories = new[] { "Unit" },
                TestType = "Unit",
                Status = status,
                Duration = TimeSpan.FromSeconds(
                    durationInSeconds)
            };
        }
    }
}