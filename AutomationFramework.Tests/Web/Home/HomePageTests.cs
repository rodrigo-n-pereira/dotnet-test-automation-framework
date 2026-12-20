using AutomationFramework.Tests.Base;
using AutomationFramework.Web.Pages;

namespace AutomationFramework.Tests.Web.Home
{
    public class HomePageTests : BaseTest
    {
        [Fact]
        [Trait("Category", "Smoke")]
        public async Task ValidateHomePageTitleAsync()
        {
            var homePage = new HomePage(Page, Logger);

            await homePage.NavigateAsync(Settings.WebBaseUrl);

            await CaptureScreenshotAsync("HomePage");

            var title = await homePage.GetTitleAsync();

            Assert.Contains("Playwright", title);
        }

        [Fact]
        [Trait("Category", "Regression")]
        public async Task ValidateGetStartedNavigationAsync()
        {
            var homePage = new HomePage(Page, Logger);

            await homePage.NavigateAsync(Settings.WebBaseUrl);

            await CaptureScreenshotAsync("HomePage");

            await homePage.ClickGetStartedAsync();

            Assert.Contains(
                "/docs/intro", homePage.GetCurrentUrl());

            await CaptureScreenshotAsync("GetStarted");
        }
    }
}