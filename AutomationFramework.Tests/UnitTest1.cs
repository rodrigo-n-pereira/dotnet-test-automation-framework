
using AutomationFramework.Tests.Base;

namespace AutomationFramework.Tests
{
    public class UnitTest1 : BaseTest
    {
        [Fact]
        public async Task ValidateBrowserLaunchAsync()
        {
            await Page.GotoAsync(Settings.WebBaseUrl);

            var title = await Page.TitleAsync();

            Assert.Contains("Playwright", title);
        }
    }
}
