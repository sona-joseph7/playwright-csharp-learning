using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightTests.Pages
{
    public class TextBoxPage{

        private readonly IPage _page;

        public TextBoxPage(IPage page){
            _page = page;
        }

        public async Task GoTo()
        {
            await _page.GotoAsync("https://demoqa.com/text-box");
        }

        public async Task FillForm(string name, string email, string cAddress, string pAddress){
            await _page.FillAsync("#userName", name);
            await _page.FillAsync("#userEmail", email);
            await _page.FillAsync("#currentAddress", cAddress);
            await _page.FillAsync("#permanentAddress", pAddress);
        }

        public async Task Submit(){
            await _page.ClickAsync("#submit");
        }
        //Action - Output Validation - TEST TO VALIDATE
        public async Task<string> GetNameOutput()
        {
            return await _page.Locator("#name").InnerTextAsync();
        }
        //test to validate email 
        public async Task<string> GetEmailOutput(){
            return await _page.Locator("#email").InnerTextAsync();
        }
    }
}