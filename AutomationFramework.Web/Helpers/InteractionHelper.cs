using Microsoft.Playwright;
using AutomationFramework.Core.Configuration;
using AutomationFramework.Core.Logging;

namespace AutomationFramework.Web.Helpers
{
    public class InteractionHelper
    {
        private readonly TestSettings _settings;
        private readonly ITestLogger? _logger;

        public InteractionHelper(ITestLogger? logger = null)
        {
            _settings = ConfigurationManager.Settings;
            _logger = logger;
        }

        public async Task HighlightAsync(ILocator locator)
        {
            if (!_settings.HighlightElements)
                return;

            WriteLog(logger =>
                logger.Debug("Highlighting element."));

            await locator.EvaluateAsync(
                @"element => {
                    element.style.outline = '3px solid #007BFF';
                    element.style.outlineOffset = '2px';
                }");

            if (_settings.InteractionDelay > 0)
            {
                WriteLog(logger =>
                    logger.Debug(
                        $"Interaction delay: " +
                        $"{_settings.InteractionDelay} ms."));

                await Task.Delay(_settings.InteractionDelay);
            }
        }

        public async Task ClickAsync(ILocator locator)
        {
            WriteLog(logger =>
                logger.Info($"Clicking element: {locator}"));

            try
            {
                await HighlightAsync(locator);

                await locator.ClickAsync();

                WriteLog(logger =>
                    logger.Info("Click completed successfully."));
            }
            catch (Exception exception)
            {
                WriteLog(logger =>
                    logger.Error(
                        $"Failed to click element: {locator}",
                        exception));

                throw;
            }
        }

        public async Task FillAsync(
            ILocator locator, string value)
        {
            WriteLog(logger =>
                logger.Info($"Filling element: {locator}"));

            try
            {
                await HighlightAsync(locator);

                await locator.FillAsync(value);

                WriteLog(logger =>
                    logger.Info("Fill completed successfully."));
            }
            catch
            {
                WriteLog(logger =>
                    logger.Error(
                        $"Failed to fill element: {locator}"));

                throw;
            }
        }

        private void WriteLog(Action<ITestLogger> logAction)
        {
            if (!_settings.EnableLogging || _logger is null)
                return;

            try
            {
                logAction(_logger);
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine(
                    $"Failed to write log: {exception.Message}");
            }
        }
    }
}