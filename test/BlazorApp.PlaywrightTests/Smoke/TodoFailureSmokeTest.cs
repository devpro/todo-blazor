using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Aspects;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Xunit;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Smoke;

public class TodoFailureSmokeTest(FaultyDatabaseWebAppFactory factory)
    : SmokeTestBase(factory), IClassFixture<FaultyDatabaseWebAppFactory>
{
    private readonly FaultyDatabaseWebAppFactory _factory = factory;

    [Fact]
    [ScreenshotOnFailure]
    public async Task EachOperation_WhenTheDatabaseFails_ShowsAnErrorAndCanBeRetried()
    {
        var password = _faker.Internet.Password(8) + "aA9!";
        _factory.IsFailing = false;
        var todoPage = await RegisterLoginUserAsync(_faker.Internet.Email(), password);

        _factory.IsFailing = true;
        await todoPage.SubmitItemAsync("first");
        await todoPage.VerifyErrorAsync("\"first\" was not saved.");
        _factory.IsFailing = false;
        await todoPage.RetryAsync();
        await todoPage.VerifyTitlesAsync("first");

        _factory.IsFailing = true;
        await todoPage.SubmitEditAsync("first", "renamed");
        await todoPage.VerifyErrorAsync("\"first\" was not renamed.");
        await todoPage.VerifyTitlesAsync("first");
        _factory.IsFailing = false;
        await todoPage.RetryAsync();
        await todoPage.VerifyTitlesAsync("renamed");

        _factory.IsFailing = true;
        await todoPage.ClickDeleteAsync("renamed");
        await todoPage.VerifyErrorAsync("\"renamed\" was not deleted.");
        await todoPage.VerifyTitlesAsync("renamed");

        await todoPage.ClickCheckboxAsync("renamed");
        await todoPage.VerifyErrorAsync("\"renamed\" was not updated.");
        await todoPage.VerifyNotDoneAsync("renamed");
        _factory.IsFailing = false;
        await todoPage.RetryAsync();
        await todoPage.OpenCompletedAsync("renamed");

        _factory.IsFailing = true;
        await Page.ReloadAsync();
        await todoPage.WaitForReadyAsync();
        await todoPage.VerifyErrorAsync("The tasks could not be loaded.");
        await todoPage.VerifyNotShownAsEmptyAsync();
        _factory.IsFailing = false;
        await todoPage.RetryAsync();
        await todoPage.OpenCompletedAsync("renamed");

        await DeleteUserAsync(todoPage, password);
    }
}
