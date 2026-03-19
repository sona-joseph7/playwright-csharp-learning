using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PlaywrightTests.Pages;

namespace PlaywrightTests.Tests
{
    [TestClass]
    public class TextBoxTests : PageTest
    {
        [TestMethod]
        public async Task FillTextBoxAndValidate()
        {
            var textBoxPage = new TextBoxPage(Page);

            await Page.GotoAsync("https://demoqa.com/text-box");
            await textBoxPage.FillForm("Sona", "sona@test.com", "Kerala", "Kerala");
            await textBoxPage.Submit();

            var output = await Page.InnerTextAsync("#output");
            Assert.IsTrue(output.Contains("Sona"));
            Assert.IsTrue(output.Contains("sona@test.com"));
            //OUTPUT VALIDATION
            var outputName = await textBoxPage.GetNameOutput();
            Assert.IsTrue(outputName.Contains("Sona"));
        }
    }

}