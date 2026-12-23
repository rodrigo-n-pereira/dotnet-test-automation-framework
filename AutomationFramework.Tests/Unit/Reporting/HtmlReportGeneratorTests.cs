using AutomationFramework.Core.Reporting;

namespace AutomationFramework.Tests.Unit.Reporting
{
    public class HtmlReportGeneratorTests
    {
        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateReportFileCreationAsync()
        {
            var directory = CreateTemporaryDirectory();

            try
            {
                var generator = new HtmlReportGenerator();

                var reportPath = await generator.GenerateAsync(
                    CreateSummary(),
                    directory);

                Assert.True(File.Exists(reportPath));

                Assert.Equal(
                    Path.Combine(directory, "Report.html"),
                    reportPath);

                Assert.True(new FileInfo(reportPath).Length > 0);
            }
            finally
            {
                DeleteDirectory(directory);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateReportContentAsync()
        {
            var directory = CreateTemporaryDirectory();

            try
            {
                var generator = new HtmlReportGenerator();

                var reportPath = await generator.GenerateAsync(
                    CreateSummary(),
                    directory);

                var html = await File.ReadAllTextAsync(
                    reportPath,
                    TestContext.Current.CancellationToken);

                Assert.Contains("<!DOCTYPE html>", html);
                Assert.Contains("Automation Framework", html);
                Assert.Contains("Execution Information", html);
                Assert.Contains("Test Results", html);
                Assert.Contains("ValidateHomePageTitleAsync", html);
                Assert.Contains("ValidateGetStartedNavigationAsync", html);
                Assert.Contains("ValidateOptionalScenarioAsync", html);
                Assert.Contains("50.00%", html);
                Assert.Contains("QA", html);
                Assert.Contains("Chromium", html);
                Assert.Contains("Smoke", html);
                Assert.Contains("Regression", html);
                Assert.Contains("class=\"status passed\"", html);
                Assert.Contains("class=\"status failed\"", html);
                Assert.Contains("class=\"status skipped\"", html);
            }
            finally
            {
                DeleteDirectory(directory);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateEmptyReportAsync()
        {
            var directory = CreateTemporaryDirectory();

            try
            {
                var manager = new TestResultManager(
                    Guid.NewGuid().ToString("N"),
                    DateTimeOffset.UtcNow);

                var summary = manager.CreateSummary(
                    manager.StartTime);

                var generator = new HtmlReportGenerator();

                var reportPath = await generator.GenerateAsync(
                    summary,
                    directory);

                var html = await File.ReadAllTextAsync(
                    reportPath,
                    TestContext.Current.CancellationToken);

                Assert.Contains(
                    "No test results available.",
                    html);

                Assert.Contains("N/A", html);
            }
            finally
            {
                DeleteDirectory(directory);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateHtmlEncodingAsync()
        {
            var directory = CreateTemporaryDirectory();

            try
            {
                var manager = new TestResultManager(
                    Guid.NewGuid().ToString("N"),
                    DateTimeOffset.UtcNow);

                manager.AddResult(new TestExecutionResult
                {
                    TestId = "TC01",
                    TestName = "<script>alert('test')</script>",
                    Status = TestStatus.Passed
                });

                var summary = manager.CreateSummary(
                    manager.StartTime.AddSeconds(1));

                var generator = new HtmlReportGenerator();

                var reportPath = await generator.GenerateAsync(
                    summary,
                    directory);

                var html = await File.ReadAllTextAsync(
                    reportPath,
                    TestContext.Current.CancellationToken);

                Assert.DoesNotContain(
                    "<script>alert('test')</script>",
                    html);

                Assert.Contains("&lt;script&gt;", html);
                Assert.Contains("&lt;/script&gt;", html);
            }
            finally
            {
                DeleteDirectory(directory);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ValidateOutputDirectoryCreationAsync()
        {
            var directory = CreateTemporaryDirectory();

            try
            {
                var outputDirectory = Path.Combine(
                    directory,
                    "Reports",
                    "Execution");

                Assert.False(
                    Directory.Exists(outputDirectory));

                var generator = new HtmlReportGenerator();

                var reportPath = await generator.GenerateAsync(
                    CreateSummary(),
                    outputDirectory);

                Assert.True(
                    Directory.Exists(outputDirectory));

                Assert.True(File.Exists(reportPath));
            }
            finally
            {
                DeleteDirectory(directory);
            }
        }

        // SAMPLE EXECUTION DATA

        private static ExecutionSummary CreateSummary()
        {
            var startTime = DateTimeOffset.UtcNow;

            var manager = new TestResultManager(
                Guid.NewGuid().ToString("N"),
                startTime);

            manager.AddResult(new TestExecutionResult
            {
                TestId = "TC01",
                TestName = "ValidateHomePageTitleAsync",
                ClassName = "HomePageTests",
                Categories = new[] { "Smoke" },
                TestType = "Web",
                Status = TestStatus.Passed,
                Environment = "QA",
                Browser = "Chromium",
                StartTime = startTime,
                EndTime = startTime.AddSeconds(2.38),
                Duration = TimeSpan.FromSeconds(2.38)
            });

            manager.AddResult(new TestExecutionResult
            {
                TestId = "TC02",
                TestName = "ValidateGetStartedNavigationAsync",
                ClassName = "HomePageTests",
                Categories = new[] { "Regression" },
                TestType = "Web",
                Status = TestStatus.Failed,
                Environment = "QA",
                Browser = "Chromium",
                StartTime = startTime.AddSeconds(3),
                EndTime = startTime.AddSeconds(7.21),
                Duration = TimeSpan.FromSeconds(4.21),
                ErrorType = "AssertionException",
                ErrorMessage = "Expected URL was not found."
            });

            manager.AddResult(new TestExecutionResult
            {
                TestId = "TC03",
                TestName = "ValidateOptionalScenarioAsync",
                ClassName = "HomePageTests",
                Categories = new[] { "Regression" },
                TestType = "Web",
                Status = TestStatus.Skipped,
                Environment = "QA",
                Browser = "Chromium",
                SkipReason = "Optional scenario."
            });

            return manager.CreateSummary(
                startTime.AddSeconds(8));
        }

        // DIRECTORY MANAGEMENT

        private static string CreateTemporaryDirectory()
        {
            return Path.Combine(
                Path.GetTempPath(),
                "AutomationFramework",
                "ReportingTests",
                Guid.NewGuid().ToString("N"));
        }

        private static void DeleteDirectory(string directory)
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(
                    directory,
                    recursive: true);
            }
        }
    }
}