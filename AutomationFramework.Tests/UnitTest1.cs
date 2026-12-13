
using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Web.Browsers;

namespace AutomationFramework.Tests
{
    public class UnitTest1
    {
        [Fact]
        public async Task ValidateBrowserLaunchAsync()
        {
            var settings = ConfigurationManager.Settings;

            using var playwright = await Playwright.CreateAsync();

            await using var browser =
                await BrowserFactory.CreateBrowserAsync(playwright);

            var page = await browser.NewPageAsync();

            page.SetDefaultTimeout(settings.DefaultTimeout);

            page.SetDefaultNavigationTimeout(settings.NavigationTimeout);

            await page.GotoAsync(settings.WebBaseUrl);

            var title = await page.TitleAsync();

            Assert.Contains("Playwright", title);
        }
    }
}
