
using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Web.Browsers;

namespace AutomationFramework.Tests.Base
{
    public abstract class BaseTest : IAsyncLifetime
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IBrowserContext? _context;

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
