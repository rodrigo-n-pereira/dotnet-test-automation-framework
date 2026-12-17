
using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;

namespace AutomationFramework.Web.Helpers
{
    public class InteractionHelper
    {
        private readonly TestSettings _settings;

        public InteractionHelper()
        {
            _settings = ConfigurationManager.Settings;
        }

        public async Task HighlightAsync(ILocator locator)
        {
            if (!_settings.HighlightElements)
                return;

            await locator.EvaluateAsync(
                @"element => {
                    element.style.outline = '3px solid #007BFF';
                    element.style.outlineOffset = '2px';
                }");

            if (_settings.InteractionDelay > 0)
            {
                await Task.Delay(_settings.InteractionDelay);
            }
        }

        public async Task ClickAsync(ILocator locator)
        {
            await HighlightAsync(locator);

            await locator.ClickAsync();
        }

        public async Task FillAsync(
            ILocator locator, string value)
        {
            await HighlightAsync(locator);

            await locator.FillAsync(value);
        }
    }
}
