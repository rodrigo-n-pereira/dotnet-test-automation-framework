using Microsoft.Playwright;
using AutomationFramework.Core.Logging;
using AutomationFramework.Tests.Base;
using AutomationFramework.Web.Factories;
using AutomationFramework.Web.Pages;

namespace AutomationFramework.Tests.Web.Factories
{
    public class PageFactoryTests : BaseTest
    {
        [Fact]
        [Trait("Category", "Integration")]
        public void ValidatePageObjectCreation()
        {
            var homePage = CreatePage<HomePage>();

            Assert.NotNull(homePage);
            Assert.IsType<HomePage>(homePage);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void ValidateIndependentPageObjectInstances()
        {
            var firstPage = CreatePage<HomePage>();
            var secondPage = CreatePage<HomePage>();

            Assert.NotSame(firstPage, secondPage);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void ValidateInvalidPageObjectConstructor()
        {
            var exception = Assert.Throws<InvalidOperationException>(
                () => CreatePage<InvalidPage>());

            Assert.Contains(
                "InvalidPage",
                exception.Message);

            Assert.Contains(
                "constructor accepting IPage and ITestLogger",
                exception.Message);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void ValidateNullPage()
        {
            Assert.Throws<ArgumentNullException>(
                () => new PageFactory(null!, Logger));
        }

        public class InvalidPage : BasePage
        {
            public InvalidPage(IPage page) : base(page)
            {
            }
        }
    }
}