using Microsoft.Playwright;
using AutomationFramework.Core.Logging;

namespace AutomationFramework.Web.Pages
{
    public class HomePage : BasePage
    {
        public HomePage(
            IPage page,
            ITestLogger? logger = null) : base(page, logger)
        {
        }

        // Locators

        private ILocator GetStartedButton =>
            Page.GetByRole(AriaRole.Link, new()
            {
                Name = "Get started",
                Exact = true
            });

        // Actions

        public async Task ClickGetStartedAsync()
        {
            await Interaction.ClickAsync(GetStartedButton);
        }
    }
}