using Microsoft.Playwright;
using AutomationFramework.Core.Logging;
using AutomationFramework.Web.Helpers;

namespace AutomationFramework.Web.Pages
{
    public abstract class BasePage
    {
        protected IPage Page { get; }

        protected InteractionHelper Interaction { get; }

        protected BasePage(
            IPage page,
            ITestLogger? logger = null)
        {
            Page = page;

            Interaction = new InteractionHelper(logger);
        }

        public async Task NavigateAsync(string url)
        {
            await Page.GotoAsync(url);
        }

        public async Task<string> GetTitleAsync()
        {
            return await Page.TitleAsync();
        }

        public string GetCurrentUrl()
        {
            return Page.Url;
        }
    }
}