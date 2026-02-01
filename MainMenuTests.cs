namespace SidUITests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class MainMenuTests : BaseTest
{
    [TestCase("")]
    public async Task FeedbackPanelWorksTest(string path) 
    { 
        // Open the page to be tested
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + path);

        //Find the menu button by data-testid and click it
        var menuButton = Page.GetByTestId("main-menu-button");
        await menuButton.ClickAsync();

        // Find and click the "Report an issue" link
        var reportIssueLink = Page.Locator("text=Сообщить о проблеме");
        await reportIssueLink.ClickAsync();

        // Check the visibility of the slide-out panel
        var feedbackPanel = Page.GetByTestId("feedback-form");
        await Expect(feedbackPanel).ToBeVisibleAsync();
                
        var submitButton = feedbackPanel.Locator("button");

        // Check submit button is disabled if no fields have text
        await Expect(submitButton).ToBeDisabledAsync();

        // Fill the first two fields in the feedback form
        var firstField = Page.Locator("#subject");
        await firstField.FillAsync("test message one");
        
        // Check submit button is disabled if only one field has text 
        await Expect(submitButton).ToBeDisabledAsync();

        var secondField = Page.Locator("#message"); 
        await secondField.FillAsync("test message two");
        
        // Check submit button is enabled when subject and massege have text
        await Expect(submitButton).ToBeEnabledAsync();
    }

    [TestCase("py-playground")]
    [TestCase("py-p5")]
    [TestCase("Any%20Random%20URL", true)]
    [TestCase("courses/5303f864-b853-4195-c165-08d493f89800")]
    [TestCase("tasks/4063021c-5ba9-4430-9b3a-2d225cd41e34")]
    public async Task FeedbackPanelButtonPresenceTest(string path, bool expectNotFound = false)
    {
        // Open the start page to be tested
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + path);

        // Check that the page exists. We are not redirected home
        Assert.That(Page.Url, Contains.Substring(path));
        if (!expectNotFound)
            await ExpectNoRedirectionToNotFound();

        // Await the element with data-testid "main-menu-button" to become visible on the page    
        await Expect(Page.GetByTestId("main-menu-button"))
                  .ToBeVisibleAsync();
    }
}