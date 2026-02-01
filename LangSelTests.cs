namespace SidUITests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class LangSelTests : BaseTest
    {
        [TestCase("ru")]
        [TestCase("en")]
        public async Task MenuEnRulocalizationTest(string localization)
        {
            // Open the start page to be tested
            await Page.GotoAsync(Configuration.LocalizedSiteRootUrl);

            // Find the language selector button by data-testid and click it
            var langSelectorButton = Page.GetByTestId("lang-selector-button");
            await langSelectorButton.ClickAsync();

            // Find the language item by data-automationid and click it
            var langMenuItem = Page.Locator($"[data-automationid='lang-sel-{localization}']");
            await langMenuItem.ClickAsync();

            // Verify that the new page's URL matches the expected URL
            await Expect(Page).ToHaveURLAsync($"{Configuration.SiteRootUrl}{localization}/");
        }

        [TestCase("py-p5")]
        [TestCase("py-playground")]
        [TestCase("Any%20Random%20URL", true)]
        [TestCase("courses/5303f864-b853-4195-c165-08d493f89800")]
        [TestCase("tasks/4063021c-5ba9-4430-9b3a-2d225cd41e34")] 
        public async Task LangSelTest(string path, bool expectNotFound = false)
        {
            // Open the start page to be tested
            await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + path);

            // Check that the page exists. We are not redirected home
            Assert.That(Page.Url, Contains.Substring(path));
            if (!expectNotFound)
                await ExpectNoRedirectionToNotFound();
            
            // Await the element with data-testid "lang-selector-button" to become visible on the page    
            await Expect(Page.GetByTestId("lang-selector-button"))
                      .ToBeVisibleAsync();
        }
    }
}









