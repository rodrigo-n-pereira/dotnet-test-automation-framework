
using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;

namespace AutomationFramework.Web.Browsers
{
    public static class BrowserFactory
    {
        public static async Task<IBrowser> CreateBrowserAsync(
            IPlaywright playwright)
        {
            var settings = ConfigurationManager.Settings;

            var options = new BrowserTypeLaunchOptions
            {
                Headless = settings.Headless
            };

            return settings.Browser.Trim().ToLowerInvariant() switch
            {
                "chromium" => await playwright.Chromium.LaunchAsync(options),

                "firefox" => await playwright.Firefox.LaunchAsync(options),

                "webkit" => await playwright.Webkit.LaunchAsync(options),

                _ => throw new NotSupportedException(
                    $"Browser '{settings.Browser}' is not supported.")
            };
        }
    }
}
