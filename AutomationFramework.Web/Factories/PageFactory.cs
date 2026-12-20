using Microsoft.Playwright;
using AutomationFramework.Core.Logging;
using AutomationFramework.Web.Pages;
using System.Reflection;

namespace AutomationFramework.Web.Factories
{
    public class PageFactory
    {
        private readonly IPage _page;
        private readonly ITestLogger? _logger;

        public PageFactory(
            IPage page,
            ITestLogger? logger = null)
        {
            _page = page ?? throw new ArgumentNullException(nameof(page));
            _logger = logger;
        }

        public T CreatePage<T>() where T : BasePage
        {
            var pageType = typeof(T);

            var constructor = pageType.GetConstructor(
                new[]
                {
                    typeof(IPage),
                    typeof(ITestLogger)
                });

            if (constructor is null)
            {
                throw new InvalidOperationException(
                    $"Page Object '{pageType.Name}' must have a public " +
                    "constructor accepting IPage and ITestLogger.");
            }

            try
            {
                return (T)constructor.Invoke(
                    new object?[] { _page, _logger });
            }
            catch (TargetInvocationException exception)
            {
                throw new InvalidOperationException(
                    $"Failed to create Page Object '{pageType.Name}'.",
                    exception.InnerException ?? exception);
            }
        }
    }
}