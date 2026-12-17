
using Microsoft.Playwright;

namespace AutomationFramework.Web.Pages
{
    public class HomePage : BasePage
    {
        public HomePage(IPage page) : base(page)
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
