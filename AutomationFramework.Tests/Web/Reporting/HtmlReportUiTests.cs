using AutomationFramework.Core.Reporting;
using AutomationFramework.Tests.Base;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace AutomationFramework.Tests.Web.Reporting
{
    public class HtmlReportUiTests : BaseTest
    {
        private ILocator Search =>
            Page.Locator("#search");

        private ILocator StatusFilter =>
            Page.Locator("#status-filter");

        private ILocator CategoryFilter =>
            Page.Locator("#category-filter");

        private ILocator ClearFilters =>
            Page.Locator("#clear-filters");

        private ILocator ResultCount =>
            Page.Locator("#result-count");

        private ILocator VisibleResults =>
            Page.Locator(".test-result:visible");

        private ILocator EmptyResults =>
            Page.Locator("#empty-results");

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateDashboardIndicatorsAsync()
        {
            await OpenReportAsync();

            await Expect(Page.Locator(".card.total strong"))
                .ToHaveTextAsync("3");

            await Expect(Page.Locator(".card.passed strong"))
                .ToHaveTextAsync("1");

            await Expect(Page.Locator(".card.failed strong"))
                .ToHaveTextAsync("1");

            await Expect(Page.Locator(".card.skipped strong"))
                .ToHaveTextAsync("1");

            await Expect(Page.Locator(".card.unknown strong"))
                .ToHaveTextAsync("0");

            await Expect(Page.Locator(".card.rate strong"))
                .ToHaveTextAsync("50.00%");

            await Expect(Page.Locator(".donut-center strong"))
                .ToHaveTextAsync("3");

            await Expect(Page.Locator(".legend-row"))
                .ToHaveCountAsync(4);

            await ValidateVisibleResultsAsync(3);

            await CaptureScreenshotAsync("DashboardIndicators");
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateStatusFilterAsync()
        {
            await OpenReportAsync();

            foreach (var status in new[]
            {
                "Passed",
                "Failed",
                "Skipped"
            })
            {
                await StatusFilter.SelectOptionAsync(status);

                await ValidateVisibleResultsAsync(1);

                await Expect(VisibleResults)
                    .ToHaveAttributeAsync("data-status", status);

                await CaptureScreenshotAsync(
                    $"StatusFilter_{status}");
            }

            await StatusFilter.SelectOptionAsync("Unknown");

            await ValidateVisibleResultsAsync(0);

            await Expect(EmptyResults)
                .ToBeVisibleAsync();
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateCategoryFilterAsync()
        {
            await OpenReportAsync();

            await CategoryFilter.SelectOptionAsync("Regression");

            await ValidateVisibleResultsAsync(2);

            await Expect(VisibleResults.Locator(".status"))
                .ToHaveTextAsync(new[] { "Skipped", "Failed" });

            await CaptureScreenshotAsync(
                "CategoryFilter_Regression");

            await CategoryFilter.SelectOptionAsync("Smoke");

            await ValidateVisibleResultsAsync(1);

            await Expect(VisibleResults)
                .ToHaveAttributeAsync("data-status", "Passed");

            await CaptureScreenshotAsync(
                "CategoryFilter_Smoke");
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateSearchFilterAsync()
        {
            await OpenReportAsync();

            await Search.FillAsync("homepage");

            await ValidateVisibleResultsAsync(1);

            await Expect(VisibleResults)
                .ToHaveAttributeAsync(
                    "data-name",
                    "ValidateHomePageTitleAsync");

            await CaptureScreenshotAsync("SearchFilter");
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateCombinedFiltersAsync()
        {
            await OpenReportAsync();

            await StatusFilter.SelectOptionAsync("Failed");

            await CategoryFilter.SelectOptionAsync("Regression");

            await Search.FillAsync("GetStarted");

            await ValidateVisibleResultsAsync(1);

            await Expect(VisibleResults)
                .ToHaveAttributeAsync(
                    "data-name",
                    "ValidateGetStartedNavigationAsync");

            await CaptureScreenshotAsync("CombinedFilters");

            await CategoryFilter.SelectOptionAsync("Smoke");

            await ValidateVisibleResultsAsync(0);

            await Expect(EmptyResults)
                .ToBeVisibleAsync();
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateClearFiltersAsync()
        {
            await OpenReportAsync();

            await StatusFilter.SelectOptionAsync("Failed");

            await CategoryFilter.SelectOptionAsync("Regression");

            await Search.FillAsync("GetStarted");

            await ValidateVisibleResultsAsync(1);

            await ClearFilters.ClickAsync();

            await Expect(Search)
                .ToHaveValueAsync(string.Empty);

            await Expect(StatusFilter)
                .ToHaveValueAsync(string.Empty);

            await Expect(CategoryFilter)
                .ToHaveValueAsync(string.Empty);

            await ValidateVisibleResultsAsync(3);

            await CaptureScreenshotAsync("ClearFilters");
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateNoMatchingResultsAsync()
        {
            await OpenReportAsync();

            await Search.FillAsync("NonExistingTest");

            await ValidateVisibleResultsAsync(0);

            await Expect(EmptyResults)
                .ToBeVisibleAsync();

            await Expect(EmptyResults)
                .ToContainTextAsync("No matching tests.");

            await CaptureScreenshotAsync("NoMatchingResults");
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateFailedTestDetailsAsync()
        {
            await OpenReportAsync();

            var result = Page.Locator(
                ".test-result[data-status='Failed']");

            var toggle = result.Locator(".detail-toggle");

            var details = result.Locator(".detail-row");

            await Expect(details).ToBeHiddenAsync();

            await toggle.ClickAsync();

            await Expect(details).ToBeVisibleAsync();

            await Expect(toggle)
                .ToHaveAttributeAsync("aria-expanded", "true");

            await Expect(toggle)
                .ToHaveTextAsync("Hide details");

            await Expect(details)
                .ToContainTextAsync("AssertionException");

            await Expect(details)
                .ToContainTextAsync("Expected URL was not found.");

            await Expect(details)
                .ToContainTextAsync("HomePageTests.cs:line 37");

            await CaptureScreenshotAsync("FailedTestDetails");

            await toggle.ClickAsync();

            await Expect(details).ToBeHiddenAsync();

            await Expect(toggle)
                .ToHaveAttributeAsync("aria-expanded", "false");

            await Expect(toggle)
                .ToHaveTextAsync("View details");
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateSkippedTestDetailsAsync()
        {
            await OpenReportAsync();

            var result = Page.Locator(
                ".test-result[data-status='Skipped']");

            await result.Locator(".detail-toggle")
                .ClickAsync();

            var details = result.Locator(".detail-row");

            await Expect(details)
                .ToBeVisibleAsync();

            await Expect(details)
                .ToContainTextAsync("Skip reason");

            await Expect(details)
                .ToContainTextAsync("Optional scenario.");

            await CaptureScreenshotAsync("SkippedTestDetails");
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateSummaryRemainsUnchangedAsync()
        {
            await OpenReportAsync();

            var summary = Page.Locator(".summary");

            var originalSummary = await summary.InnerTextAsync();

            await StatusFilter.SelectOptionAsync("Failed");

            await ValidateVisibleResultsAsync(1);

            await Expect(summary)
                .ToHaveTextAsync(originalSummary);

            await Expect(Page.Locator(".card.rate strong"))
                .ToHaveTextAsync("50.00%");

            await CaptureScreenshotAsync("UnchangedSummary");
        }

        private async Task ValidateVisibleResultsAsync(
            int expectedCount)
        {
            await Expect(VisibleResults)
                .ToHaveCountAsync(expectedCount);

            await Expect(ResultCount)
                .ToHaveTextAsync(
                    $"Showing {expectedCount} of 3 tests");
        }

        private async Task OpenReportAsync()
        {
            var directory = Path.Combine(
                Path.GetTempPath(),
                "AutomationFramework",
                "HtmlReportUiTests",
                Guid.NewGuid().ToString("N"));

            try
            {
                var generator = new HtmlReportGenerator();

                var reportPath = await generator.GenerateAsync(
                    CreateSummary(),
                    directory);

                var html = await File.ReadAllTextAsync(
                    reportPath,
                    TestContext.Current.CancellationToken);

                await Page.SetContentAsync(html);

                await Expect(Page.Locator("h1"))
                    .ToHaveTextAsync("Automation Framework");

                await ValidateVisibleResultsAsync(3);
            }
            finally
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(
                        directory,
                        recursive: true);
                }
            }
        }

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
                ErrorMessage = "Expected URL was not found.",
                StackTrace =
                    "at HomePageTests." +
                    "ValidateGetStartedNavigationAsync() " +
                    "in HomePageTests.cs:line 37"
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
    }
}