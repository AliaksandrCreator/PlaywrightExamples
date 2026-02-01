namespace SidUITests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class DownloadFunctionalityTests : BaseTest
{
    [TestCase("py-playground", PyPlaygroundStorageId)]
    [TestCase("py-p5", PyP5StorageId)]
    public async Task DownloadWorksTest(string path, string storageItemId)
    {
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + path);

        var textInEditor = await GetSolutionFromSessionStorage(storageItemId);

        var downloadButton = Page.GetByTestId("program-download-button");
        await downloadButton.ClickAsync();

        var saveButton = Page.GetByTestId("confirm-prompt-button");

        // Click the "OK" button and handle the download
        var download = await Page.RunAndWaitForDownloadAsync(async () =>
        {
            await saveButton.ClickAsync();
        });

        var downloadedFilePath = await download.PathAsync();

        var fileContent = await File.ReadAllTextAsync(downloadedFilePath);

        Assert.That(textInEditor, Is.EqualTo(fileContent));
    }

    [TestCase("py-playground")]
    public async Task CancelButtonTest(string path)
    {
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + path);

        var downloadButton = Page.GetByTestId("program-download-button");
        await downloadButton.ClickAsync();

        var cancelButton = Page.GetByTestId("cancel-prompt-button");
        await cancelButton.ClickAsync();

        await Expect(cancelButton).Not.ToBeVisibleAsync();
    }

    [TestCase("filename", "filename.py")]
    [TestCase("filename.py", "filename.py")]
    public async Task CorrectFileNameTest(string newFileName, string expectedFileName)
    {
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + "py-playground");

        var downloadButton = Page.GetByTestId("program-download-button");
        await downloadButton.ClickAsync();

        var promptInput = Page.GetByTestId("prompt-input");
        await promptInput.FillAsync(newFileName);

        var saveButton = Page.GetByTestId("confirm-prompt-button");

        // Click the "OK" button and handle the download
        var download = await Page.RunAndWaitForDownloadAsync(async () =>
        {
            await saveButton.ClickAsync();
        });

        Assert.That( download.SuggestedFilename, Is.EqualTo(expectedFileName));
    }
    
    [TestCase("", "program.py")]
    [TestCase("testfilename", "testfilename.py")]
    public async Task SaveFileWhenPressingEnterTest(string newFileName, string expectedFileName)
    {
        await Page.GotoAsync(Configuration.LocalizedSiteRootUrl + "py-playground");

        var downloadButton = Page.GetByTestId("program-download-button");
        await downloadButton.ClickAsync();

        var promptInput = Page.GetByTestId("prompt-input");
        if (!string.IsNullOrEmpty(newFileName))
        {
            await promptInput.FillAsync(newFileName);
        }

        var download = await Page.RunAndWaitForDownloadAsync(async () =>
        {
            await promptInput.PressAsync("Enter");
        });

        Assert.That(download.SuggestedFilename, Is.EqualTo(expectedFileName));
    }
}



