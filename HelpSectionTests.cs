namespace SidUITests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class HelpSectionTests : BaseTest
{
    [TestCase("py-playground", true)]
    [TestCase("py-p5", false)]
    public async Task HelpToggleTest(string path, bool isFullCheck)
    {
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + path);

        var helpButton = Page.GetByTestId("help-button");
        await Expect(helpButton).ToBeVisibleAsync();

        if (isFullCheck)
        {
            var helpPanel = Page.GetByTestId("help-panel");

            await helpButton.ClickAsync();
            await Expect(helpPanel).ToBeVisibleAsync();

            await helpButton.ClickAsync();
            await Expect(helpPanel).Not.ToBeVisibleAsync();
        }
    }

    [TestCase("e05c40d9-57f6-454f-9e94-2c954508b1f3", Description = "turtle")]
    [TestCase("9b0cc346-7508-413d-8e18-019b73d1e091", Description = "Robot")]
    [TestCase("03973fad-d775-45b2-b788-9a15cbf3000b", Description = "IO Python")]
    public async Task HelpButtonVisibilityTest(string taskId)
    {
        await Page.GotoAsync(taskId);
        var helpButton = Page.GetByTestId("help-button");
        await Expect(helpButton).ToBeVisibleAsync();
    }

    [TestCase("py-playground")]
    public async Task InsetrtCommandTest(string path)
    {
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + path);

        await Page.GetByTestId("help-button").ClickAsync();

        await AceEditSetValueAsync("");

        // Locate the first help command button
        var firstCommand = Page.GetByTestId("help-panel").Locator("button.p-button").First;

        var commandText = await firstCommand.InnerTextAsync();

        await firstCommand.ClickAsync();

        var content = await AceEditGetValueAsync();

        Assert.That(content, Does.Contain(commandText));
    }
}

