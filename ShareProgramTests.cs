namespace SidUITests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class ShareProgramTests : BaseTest
{
    [TestCase("py-playground", PyPlaygroundStorageId)]

    public async Task ShareTest(string path, string storageItemId)
    {
        await Page.Context.GrantPermissionsAsync(["clipboard-read","clipboard-write"]);

        await OpenPyPlaygroundWithSolution("new code program");

        var textInEditor = await GetSolutionFromSessionStorage(storageItemId);

        var shareButton = Page.GetByTestId("program-share-button");
        await shareButton.ClickAsync();

        var copyButton = Page.GetByTestId("program-share-copy-button");
        await copyButton.ClickAsync();

        var copiedShareUrl = await Page.EvaluateAsync<string>("navigator.clipboard.readText()");

        await Page.GotoAsync(copiedShareUrl);

        var textInShareEditor = await GetSolutionFromSessionStorage(storageItemId);

        Assert.That(textInEditor, Is.EqualTo(textInShareEditor));
    }

    [TestCase("py-playground")]
    [TestCase("py-p5")]
    public async Task VisibilityShareButtonTest(string path)
    {
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + path);

        var shareButton = Page.GetByTestId("program-share-button");
        await Expect(shareButton).ToBeVisibleAsync();
    }

    [TestCase("py-p5", "Copy")]
    [TestCase("py-p5", "Escape")]
    [TestCase("py-p5", "CloseX")]
    public async Task ShareDialogCloseTest(string path, string closeMethod)
    {
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + path);

        var shareButton = Page.GetByTestId("program-share-button");
        await shareButton.ClickAsync();

        var copyButton = Page.GetByTestId("program-share-copy-button");
        await Expect(copyButton).ToBeVisibleAsync();

        switch (closeMethod)
        {
            case "Copy":
                await copyButton.ClickAsync();
                break;

            case "Escape":
                await Page.Keyboard.PressAsync("Escape");
                break;

            case "CloseX":
                var closeButton = Page.Locator(".p-dialog-header-close");
                await closeButton.ClickAsync();
                break;

            default:
                throw new ArgumentException($"Unknown close method: {closeMethod}");
        }

        await Expect(copyButton).Not.ToBeVisibleAsync();
        Assert.That(Page.Url.EndsWith(path), Is.True);
    }
}

