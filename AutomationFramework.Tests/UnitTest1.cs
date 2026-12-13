using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;

namespace AutomationFramework.Tests
{
    public class UnitTest1
    {
        [Fact]
        public async Task ValidateBrowserLaunchAsync()
        {
            var settings = ConfigurationManager.Settings;

            using var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = settings.Headless
                });

            var page = await browser.NewPageAsync();

            page.SetDefaultTimeout(settings.DefaultTimeout);

            page.SetDefaultNavigationTimeout(settings.NavigationTimeout);

            await page.GotoAsync(settings.WebBaseUrl);

            var title = await page.TitleAsync();

            Assert.Contains("Playwright", title);
        }
    }
}