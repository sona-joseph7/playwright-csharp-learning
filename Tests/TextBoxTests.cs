using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PlaywrightTests.Pages;

namespace PlaywrightTests.Tests
{
    [TestClass]
    public class TextBoxTests : PageTest
    {
        [TestMethod]
        [TestCategory("Smoke")]
        public async Task FillTextBoxAndValidate()
        {
            var textBoxPage = new TextBoxPage(Page);
            var name = "Sona";
            var email = "sona@test.com";
            var cAddress = "Kerala";
            var pAddress = "Kerala";

            await Page.GotoAsync("https://demoqa.com/text-box");
            await textBoxPage.FillForm(name, email, cAddress, pAddress);
            await textBoxPage.Submit();

            //OUTPUT VALIDATION
            var output = await textBoxPage.GetNameOutput();
            Assert.IsTrue(output.Contains("Sona"));
            var outputEmail = await textBoxPage.GetEmailOutput();
            Assert.IsTrue(outputEmail.Contains("sona@test.com"));
        }
        [TestMethod]
        public async Task FillTextBoxWithDifferentData(){
            var textBoxPage = new TextBoxPage(Page);

                var name = "Test User";
                var email = "testuser@gmail.com";
                var cAddress = "Address1";
                var pAddress = "Address2";

                await Page.GotoAsync("https://demoqa.com/text-box");
                await textBoxPage.FillForm(name, email, cAddress, pAddress);
                await textBoxPage.Submit();

                var output = await textBoxPage.GetNameOutput();
                Assert.IsTrue(output.Contains("Test User"));
        }
    }

}