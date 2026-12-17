
using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Core.Evidence;
using AutomationFramework.Web.Browsers;
using AutomationFramework.Web.Helpers;
using System.Runtime.CompilerServices;

namespace AutomationFramework.Tests.Base
{
    public abstract class BaseTest : IAsyncLifetime
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IBrowserContext? _context;

        private EvidenceManager? _evidenceManager;
        private ScreenshotHelper? _screenshotHelper;

        protected IPage Page { get; private set; } = null!;

        protected TestSettings Settings =>
            ConfigurationManager.Settings;

        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();

            _browser = await BrowserFactory
                .CreateBrowserAsync(_playwright);

            _context = await _browser.NewContextAsync();

            Page = await _context.NewPageAsync();

            Page.SetDefaultTimeout(
                Settings.DefaultTimeout);

            Page.SetDefaultNavigationTimeout(
                Settings.NavigationTimeout);
        }

        protected async Task<string?> CaptureScreenshotAsync(
            string evidenceName,
            [CallerMemberName] string testName = "")
        {
            if (!Settings.CaptureScreenshot)
                return null;

            _evidenceManager ??=
                new EvidenceManager(testName);

            _screenshotHelper ??=
                new ScreenshotHelper(Page, _evidenceManager);

            return await _screenshotHelper
                .CaptureAsync(evidenceName);
        }

        public async Task DisposeAsync()
        {
            try
            {
                if (_context is not null)
                    await _context.CloseAsync();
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
                }
            }
        }
    }
}
