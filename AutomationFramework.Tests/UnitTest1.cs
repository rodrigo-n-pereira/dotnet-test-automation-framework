using Microsoft.Playwright;

namespace AutomationFramework.Tests
{
    public class UnitTest1
    {
        [Fact]
        public async Task ValidateBrowserLaunchAsync()
        {
            using var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            await page.GotoAsync("https://playwright.dev/");

            var title = await page.TitleAsync();

            Assert.Contains("Playwright", title);
        }
    }
}