using AutomationFramework.Core.Reporting;
using Microsoft.Playwright;
using System.IO.Compression;
using static Microsoft.Playwright.Assertions;

namespace AutomationFramework.Tests.Web.Reporting
{
    public class HtmlReportEvidenceTests
    {
        [Fact]
        [Trait("Category", "Integration")]
        public Task ValidateScreenshotEvidenceAsync() => WithReportAsync(async (page, root) =>
        {
            var details = await ExpandAsync(page);
            await ValidateImageAsync(details);
            await ValidateLinkAsync(page, details.Locator(".screenshot-link"),
                Path.Combine(root, "Scenario", "Screenshots", "001_HomePage.png"));
        });

        [Fact]
        [Trait("Category", "Integration")]
        public Task ValidateVideoEvidenceAsync() => WithReportAsync(async (page, root) =>
        {
            var details = await ExpandAsync(page);
            var video = details.Locator("video");
            await Expect(video).ToBeVisibleAsync();
            Assert.True(await video.EvaluateAsync<bool>("v => v.controls"));
            await video.EvaluateAsync("v => { v.muted = true; v.play().catch(() => {}); }");
            await page.WaitForFunctionAsync("() => { const v = document.querySelector('video'); return v && v.currentTime > 0 && v.readyState >= 2; }");
            Assert.True(await video.EvaluateAsync<bool>("v => v.videoWidth > 0 && !v.error"));
            await ValidateLinkAsync(page, details.Locator(".video-item a"),
                Path.Combine(root, "Scenario", "Videos", "execution.webm"));
        });

        [Fact]
        [Trait("Category", "Integration")]
        public Task ValidateLogEvidenceAsync() => WithReportAsync(async (page, root) =>
        {
            var details = await ExpandAsync(page);
            var link = details.Locator(".log-link");
            await ValidateLinkAsync(page, link, Path.Combine(root, "Scenario", "execution.log"));
            var popup = await page.RunAndWaitForPopupAsync(() => link.ClickAsync());
            try
            {
                await Expect(popup.Locator("body")).ToContainTextAsync("Sample execution log");
            }
            finally { await popup.CloseAsync(); }
        });

        [Fact]
        [Trait("Category", "Integration")]
        public Task ValidateTraceEvidenceAsync() => WithReportAsync(async (page, root) =>
        {
            var details = await ExpandAsync(page);
            var link = details.Locator(".trace-link");
            await ValidateLinkAsync(page, link, Path.Combine(root, "Scenario", "Traces", "trace.zip"));
            var download = await page.RunAndWaitForDownloadAsync(() => link.ClickAsync());
            Assert.Equal("trace.zip", download.SuggestedFilename);
            var downloadedPath = Path.Combine(root, "downloaded-trace.zip");
            await download.SaveAsAsync(downloadedPath);
            using var archive = ZipFile.OpenRead(downloadedPath);
            Assert.NotNull(archive.GetEntry("sample.txt"));
        });

        [Fact]
        [Trait("Category", "Integration")]
        public Task ValidateMissingEvidenceAsync() => WithReportAsync(async (page, root) =>
        {
            var details = await ExpandAsync(page);
            await Expect(details.Locator(".no-evidence")).ToHaveTextAsync("No evidence available.");
            await Expect(details.Locator(".evidence a, .evidence img, .evidence video")).ToHaveCountAsync(0);
        }, mode: "missing");

        [Fact]
        [Trait("Category", "Integration")]
        public Task ValidateExternalEvidenceRejectionAsync() => WithReportAsync(async (page, root) =>
        {
            var details = await ExpandAsync(page);
            await Expect(details.Locator(".no-evidence")).ToBeVisibleAsync();
            await Expect(details.Locator(".evidence a, .evidence img, .evidence video")).ToHaveCountAsync(0);
        }, mode: "external");

        [Fact]
        [Trait("Category", "Integration")]
        public Task ValidateSpecialCharactersInPathsAsync() => WithReportAsync(async (page, root) =>
        {
            var details = await ExpandAsync(page);
            await ValidateImageAsync(details);
            var link = details.Locator(".screenshot-link");
            await ValidateLinkAsync(page, link, Path.Combine(root, "Scenario", "Screenshots", "001_ação #100%.png"));
            var href = await link.GetAttributeAsync("href");
            Assert.NotNull(href);
            Assert.Contains("%23", href);
            Assert.Contains("%25", href);
            Assert.Contains("%20", href);
        }, mode: "special");

        [Fact]
        [Trait("Category", "Integration")]
        public Task ValidateReportPortabilityAsync() => WithReportAsync(async (page, root) =>
        {
            var details = await ExpandAsync(page);
            await ValidateImageAsync(details);
            await ValidateLinkAsync(page, details.Locator(".log-link"), Path.Combine(root, "Scenario", "execution.log"));
            await ValidateLinkAsync(page, details.Locator(".trace-link"), Path.Combine(root, "Scenario", "Traces", "trace.zip"));
            await ValidateLinkAsync(page, details.Locator(".video-item a"), Path.Combine(root, "Scenario", "Videos", "execution.webm"));
        }, mode: "portable");

        private static async Task<ILocator> ExpandAsync(IPage page)
        {
            var result = page.Locator(".test-result[data-status='Failed']");
            await result.Locator(".detail-toggle").ClickAsync();
            var details = result.Locator(".detail-row");
            await Expect(details).ToBeVisibleAsync();
            return details;
        }

        private static async Task ValidateImageAsync(ILocator details)
        {
            var image = details.Locator(".screenshot-link img");
            await Expect(image).ToBeVisibleAsync();
            await image.ScrollIntoViewIfNeededAsync();
            await Expect(image).ToHaveJSPropertyAsync("complete", true);
            Assert.True(await image.EvaluateAsync<bool>("img => img.naturalWidth > 0"));
        }

        private static async Task ValidateLinkAsync(IPage page, ILocator link, string expectedPath)
        {
            await Expect(link).ToBeVisibleAsync();
            var href = await link.GetAttributeAsync("href");
            Assert.NotNull(href);
            Assert.StartsWith("./", href);
            var resolved = new Uri(new Uri(page.Url), href);
            Assert.True(resolved.IsFile);
            Assert.Equal(Path.GetFullPath(expectedPath), resolved.LocalPath);
            Assert.True(File.Exists(resolved.LocalPath));
        }

        private static async Task WithReportAsync(Func<IPage, string, Task> validate, string mode = "normal")
        {
            var workspace = Path.Combine(Path.GetTempPath(), "AutomationFramework", "EvidenceUiTests", Guid.NewGuid().ToString("N"));
            var root = Path.Combine(workspace, "Report");
            try
            {
                var summary = CreateSummary(root, workspace, mode);
                var reportPath = await new HtmlReportGenerator().GenerateAsync(summary, root);
                if (mode == "portable")
                {
                    var moved = Path.Combine(workspace, "Moved report");
                    Directory.Move(root, moved);
                    root = moved;
                    reportPath = Path.Combine(root, "Report.html");
                }

                using var playwright = await Playwright.CreateAsync();
                await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
                await using var context = await browser.NewContextAsync(new() { AcceptDownloads = true });
                var page = await context.NewPageAsync();
                page.SetDefaultTimeout(10000);
                await page.GotoAsync(new Uri(Path.GetFullPath(reportPath)).AbsoluteUri);
                await validate(page, root);
            }
            finally
            {
                if (Directory.Exists(workspace))
                    Directory.Delete(workspace, recursive: true);
            }
        }

        private static ExecutionSummary CreateSummary(string root, string workspace, string mode)
        {
            var testDirectory = Path.Combine(root, "Scenario");
            Directory.CreateDirectory(testDirectory);
            var evidenceRoot = mode == "external" ? Path.Combine(workspace, "External") : testDirectory;
            var screenshot = Path.Combine(evidenceRoot, "Screenshots", mode == "special" ? "001_ação #100%.png" : "001_HomePage.png");
            var video = Path.Combine(evidenceRoot, "Videos", "execution.webm");
            var log = Path.Combine(evidenceRoot, "execution.log");
            var trace = Path.Combine(evidenceRoot, "Traces", "trace.zip");
            if (mode != "missing")
            {
                Directory.CreateDirectory(Path.GetDirectoryName(screenshot)!);
                Directory.CreateDirectory(Path.GetDirectoryName(video)!);
                Directory.CreateDirectory(Path.GetDirectoryName(trace)!);
                File.WriteAllBytes(screenshot, Convert.FromBase64String(PngFixture));
                File.WriteAllBytes(video, Convert.FromBase64String(WebmFixture));
                File.WriteAllText(log, "Sample execution log");
                using var archive = ZipFile.Open(trace, ZipArchiveMode.Create);
                archive.CreateEntry("sample.txt");
            }

            var start = DateTimeOffset.UtcNow;
            var manager = new TestResultManager(Guid.NewGuid().ToString("N"), start);
            manager.AddResult(new TestExecutionResult
            {
                TestId = "TC01",
                TestName = "Scenario",
                ClassName = "EvidenceTests",
                Status = TestStatus.Failed,
                TestType = "Web",
                Categories = new[] { "Regression" },
                Environment = "QA",
                Browser = "Chromium",
                StartTime = start,
                EndTime = start.AddSeconds(1),
                Duration = TimeSpan.FromSeconds(1),
                EvidenceDirectory = testDirectory,
                Screenshots = new[] { screenshot },
                Videos = new[] { video },
                LogPath = log,
                TracePath = trace
            });
            return manager.CreateSummary(start.AddSeconds(1));
        }

        // Valid, tiny media fixtures; the ZIP tests download only, not Trace Viewer semantics.
        private const string PngFixture = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAIAAAD8GO2jAAAAKUlEQVR4nO3NMQEAAAjDsIF/z2ACvlRAU8nks369AwAAAAAAAAAAgMMWocYBP7wfsd0AAAAASUVORK5CYII=";
        private const string WebmFixture = "GkXfo59ChoEBQveBAULygQRC84EIQoKEd2VibUKHgQJChYECGFOAZwEAAAAAAAPPEU2bdLpNu4tTq4QVSalmU6yBoU27i1OrhBZUrmtTrIHWTbuMU6uEElTDZ1OsggEjTbuMU6uEHFO7a1OsggO57AEAAAAAAABZAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAVSalmsCrXsYMPQkBNgIxMYXZmNjEuNy4xMDNXQYxMYXZmNjEuNy4xMDNEiYhAn0AAAAAAABZUrmvIrgEAAAAAAAA/14EBc8WIB1oFFHKJ6dGcgQAitZyDdW5kiIEAhoVWX1ZQOIOBASPjg4QF9eEA4JCwgUC6gUCagQJVsIRVuYEBElTDZ/tzc59jwIBnyJlFo4dFTkNPREVSRIeMTGF2ZjYxLjcuMTAzc3PWY8CLY8WIB1oFFHKJ6dFnyKFFo4dFTkNPREVSRIeUTGF2YzYxLjE5LjEwMSBsaWJ2cHhnyKFFo4hEVVJBVElPTkSHkzAwOjAwOjAyLjAwMDAwMDAwMAAfQ7Z1QhDngQCjw4EAAICQAwCdASpAAEAAAEcIhYWIhYSIAgICdaoD+AIG6EFcMdITAFVYAP7/TRL//FhX8WFfxYV/8WFf/PzO7cX85gCjloEAZADRAQABEBAAGAAYWC/0AAiOgACjloEAyADRAQABEBAAGAAYWC/0AAiOgACjloEBLADRAQABEBAAGAAYWC/0AAiOgACjloEBkADRAQABEBAAGAAYWC/0AAiOgACjloEB9ADRAQABEBAAGAAYWC/0AAiOgACjloECWADRAQABEBAAGAAYWC/0AAiOgACjloECvADRAQABEBAUYABhYL/QACI6AACjloEDIADRAQABEBAAGAAYWC/0AAiOgACjloEDhADRAQABEBAAGAAYWC/0AAiOgACjloED6ADRAQABEBAAGAAYWC/0AAiOgACjloEETADRAQABEBAAGAAYWC/0AAiOgACjloEEsADRAQABEBAAGAAYWC/0AAiOgACjloEFFADRAQABEBAAGAAYWC/0AAiOgACjloEFeADRAQABEBAAGAAYWC/0AAiOgACjloEF3ADRAQABEBAAGAAYWC/0AAiOgACjloEGQADRAQABEBAAGAAYWC/0AAiOgACjloEGpADRAQABEBAAGAAYWC/0AAiOgACjloEHCADRAQABEBAUYABhYL/QACI6AACjloEHbADRAQABEBAAGAAYWC/0AAiOgAAcU7trkbuPs4EAt4r3gQHxggGj8IED";
    }
}
