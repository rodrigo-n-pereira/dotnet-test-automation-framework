
using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Core.Evidence;
using AutomationFramework.Web.Browsers;
using AutomationFramework.Web.Helpers;

namespace AutomationFramework.Tests.Base
{
    public abstract class BaseTest : IAsyncLifetime
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IBrowserContext? _context;

        private EvidenceManager? _evidenceManager;
        private ScreenshotHelper? _screenshotHelper;
        private VideoHelper? _videoHelper;

        private IVideo? _video;
        private string? _temporaryVideoDirectory;

        protected IPage Page { get; private set; } = null!;

        protected TestSettings Settings =>
            ConfigurationManager.Settings;

        public async ValueTask InitializeAsync()
        {
            var testName =
                TestContext.Current.Test?.TestDisplayName
                ?? "UnknownTest";

            TestContext.Current.TestOutputHelper?.WriteLine(
                $"Test name: {testName}");

            _playwright = await Playwright.CreateAsync();

            _browser = await BrowserFactory
                .CreateBrowserAsync(_playwright);

            await InitializeContextAsync(testName);
        }

        private async Task InitializeContextAsync(
            string testName)
        {
            _evidenceManager = new EvidenceManager(testName);

            _videoHelper = new VideoHelper(_evidenceManager);

            var options = new BrowserNewContextOptions();

            if (Settings.RecordVideoOnFailure)
            {
                _temporaryVideoDirectory =
                    _videoHelper.CreateTemporaryDirectory();

                options.RecordVideoDir =
                    _temporaryVideoDirectory;

                options.RecordVideoSize = new()
                {
                    Width = 1280,
                    Height = 720
                };
            }

            _context = await _browser!.NewContextAsync(options);

            Page = await _context.NewPageAsync();

            _video = Page.Video;

            Page.SetDefaultTimeout(
                Settings.DefaultTimeout);

            Page.SetDefaultNavigationTimeout(
                Settings.NavigationTimeout);

            _screenshotHelper = new ScreenshotHelper(
                Page, _evidenceManager);
        }

        protected async Task<string?> CaptureScreenshotAsync(
            string evidenceName)
        {
            if (!Settings.CaptureScreenshot)
                return null;

            if (_screenshotHelper is null)
            {
                throw new InvalidOperationException(
                    "Screenshot helper has not been initialized.");
            }

            return await _screenshotHelper
                .CaptureAsync(evidenceName);
        }

        public async ValueTask DisposeAsync()
        {
            var testResult =
                TestContext.Current.TestState?.Result;

            bool testFailed =
                testResult == TestResult.Failed;

            TestContext.Current.TestOutputHelper?.WriteLine(
                $"Test result: {testResult?.ToString() ?? "Unavailable"}");

            try
            {
                if (testFailed &&
                    Page is not null &&
                    !Page.IsClosed)
                {
                    try
                    {
                        await CaptureScreenshotAsync("Failure");
                    }
                    catch (Exception evidenceException)
                    {
                        Console.Error.WriteLine(
                            $"Failed to capture screenshot: " +
                            $"{evidenceException.Message}");
                    }
                }

                if (_context is not null)
                    await _context.CloseAsync();

                if (_videoHelper is not null)
                {
                    try
                    {
                        await _videoHelper.ProcessVideoAsync(
                            _video, testFailed);
                    }
                    catch (Exception videoException)
                    {
                        Console.Error.WriteLine(
                            $"Failed to process video: " +
                            $"{videoException.Message}");
                    }
                }
            }
            finally
            {
                try
                {
                    if (_browser is not null)
                        await _browser.CloseAsync();
                }
                finally
                {
                    _playwright?.Dispose();

                    try
                    {
                        _videoHelper?.DeleteTemporaryDirectory(
                            _temporaryVideoDirectory);
                    }
                    catch (Exception cleanupException)
                    {
                        Console.Error.WriteLine(
                            $"Failed to delete temporary directory: " +
                            $"{cleanupException.Message}");
                    }
                }
            }
        }
    }
}
