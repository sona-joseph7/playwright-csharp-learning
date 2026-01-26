using Microsoft.Playwright;

namespace PlaywrightTests.Pages
{
    public class HomePage
    {
        private readonly IPage _page;

        public HomePage(IPage page)
        {
            _page = page;
        }

        public async Task GoTo()
        {
            await _page.GotoAsync("https://example.com");
        }

        public async Task<string> GetTitle()
        {
            return await _page.TitleAsync();
        }
        
        public async Task<bool> IsHeadingVisible()
        {
            return await _page.Locator("h1").IsVisibleAsync();
        }
    }
}