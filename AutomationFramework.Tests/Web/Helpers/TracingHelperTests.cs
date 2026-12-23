using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Core.Evidence;
using AutomationFramework.Web.Helpers;
using System.IO.Compression;

namespace AutomationFramework.Tests.Web.Helpers
{
    public class TracingHelperTests
    {
        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateTraceSavedOnFailureAsync()
        {
            await ValidateTracingAsync(
                nameof(ValidateTraceSavedOnFailureAsync),
                enableTracing: true,
                testFailed: true,
                expectedTrace: true);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateTraceDiscardedOnSuccessAsync()
        {
            await ValidateTracingAsync(
                nameof(ValidateTraceDiscardedOnSuccessAsync),
                enableTracing: true,
                testFailed: false,
                expectedTrace: false);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateTracingDisabledAsync()
        {
            await ValidateTracingAsync(
                nameof(ValidateTracingDisabledAsync),
                enableTracing: false,
                testFailed: true,
                expectedTrace: false);
        }

        private async Task ValidateTracingAsync(
            string testName,
            bool enableTracing,
            bool testFailed,
            bool expectedTrace)
        {
            var settings = new TestSettings
            {
                EnableTracing = enableTracing
            };

            var temporaryDirectory = Path.Combine(
                Path.GetTempPath(),
                "AutomationFramework",
                "TracingHelperTests",
                Guid.NewGuid().ToString("N"));

            try
            {
                var evidenceManager = new EvidenceManager(
                    testName,
                    temporaryDirectory);

                using var playwright =
                    await Playwright.CreateAsync();

                await using var browser =
                    await playwright.Chromium.LaunchAsync(new()
                    {
                        Headless = true
                    });

                await using var context =
                    await browser.NewContextAsync();

                var tracingHelper = new TracingHelper(
                    context,
                    evidenceManager,
                    settings);

                await tracingHelper.StartAsync();

                var page = await context.NewPageAsync();

                await page.SetContentAsync(
                    "<html><body>" +
                    "<button id='test-button'>Click me</button>" +
                    "</body></html>");

                await page.Locator("#test-button")
                    .ClickAsync();

                await tracingHelper.StopAsync(testFailed);

                var tracePath = Path.Combine(
                    evidenceManager.TracesDirectory,
                    "trace.zip");

                if (expectedTrace)
                {
                    Assert.True(
                        Directory.Exists(
                            evidenceManager.TracesDirectory));

                    Assert.True(File.Exists(tracePath));

                    Assert.True(
                        new FileInfo(tracePath).Length > 0);

                    using var archive =
                        ZipFile.OpenRead(tracePath);

                    Assert.NotEmpty(archive.Entries);
                }
                else
                {
                    Assert.False(File.Exists(tracePath));

                    Assert.False(
                        Directory.Exists(
                            evidenceManager.TracesDirectory));
                }
            }
            finally
            {
                if (Directory.Exists(temporaryDirectory))
                {
                    Directory.Delete(
                        temporaryDirectory,
                        recursive: true);
                }
            }
        }
    }
}