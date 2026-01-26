using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PlaywrightTests.Pages;

namespace PlaywrightTests.Tests
{
    [TestClass]
    public class HomeTests : PageTest
    {
        [TestMethod]
        public async Task ValidateHomePageTitle()
        {
            var homePage = new HomePage(Page);

            await homePage.GoTo();
            var title = await homePage.GetTitle();

            Assert.AreEqual("Example Domain", title);

            var isVisible = await homePage.IsHeadingVisible();
            Assert.IsTrue(isVisible);
        }
    }
}