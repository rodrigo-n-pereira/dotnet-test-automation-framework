using Microsoft.Playwright;

namespace AutomationFramework.Web.Pages
{
    public abstract class BasePage
    {
        protected IPage Page { get; }

        protected BasePage(IPage page)
        {
            Page = page;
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