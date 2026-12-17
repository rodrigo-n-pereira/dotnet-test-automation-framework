
using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Core.Evidence;

namespace AutomationFramework.Web.Helpers
{
    public class ScreenshotHelper
    {
        private readonly IPage _page;
        private readonly EvidenceManager _evidenceManager;
        private readonly TestSettings _settings;

        public ScreenshotHelper(
            IPage page,
            EvidenceManager evidenceManager)
        {
            _page = page;
            _evidenceManager = evidenceManager;
            _settings = ConfigurationManager.Settings;
        }

        public async Task<string?> CaptureAsync(
            string evidenceName)
        {
            if (!_settings.CaptureScreenshot)
                return null;

            var filePath = _evidenceManager
                .GetScreenshotPath(evidenceName);

            await _page.ScreenshotAsync(new()
            {
                Path = filePath,
                FullPage = true
            });

            return filePath;
        }
    }
}
