using AutomationFramework.Tests.Base;
using AutomationFramework.Web.Helpers;

namespace AutomationFramework.Tests.Web.Helpers
{
    public class InteractionHelperTests : BaseTest
    {
        [Fact]
        [Trait("Category", "Integration")]
        public async Task ValidateFillInteractionAsync()
        {
            await Page.SetContentAsync(
                """
                <html>
                    <body>
                        <input id="password" type="password" />
                    </body>
                </html>
                """);

            var interaction = new InteractionHelper(Logger);

            var passwordField = Page.Locator("#password");

            const string testPassword = "TestPassword123!";

            await interaction.FillAsync(
                passwordField, testPassword);

            var actualValue =
                await passwordField.InputValueAsync();

            Assert.Equal(testPassword, actualValue);
        }
    }
}