using System.Threading.Tasks;
using AwesomeAssertions;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Aspects;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Xunit;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Smoke;

public class TodoSmokeTest(KestrelWebAppFactory<Program> factory)
    : SmokeTestBase(factory), IClassFixture<KestrelWebAppFactory<Program>>
{
    [Fact]
    [ScreenshotOnFailure]
    public async Task ManageTodo_WithCreateUpdateDelete_Succeeds()
    {
        var userInfo = new { Email = _faker.Internet.Email(), Password = _faker.Internet.Password(8) + "aA9!" };

        var todoPage = await RegisterLoginUserAsync(userInfo.Email, userInfo.Password);
        var task1 = _faker.Company.CatchPhrase();
        await todoPage.AddItemAsync(task1);
        await todoPage.CompleteAsync(task1);
        await todoPage.OpenCompletedAsync(task1);
        await todoPage.SaveEditAsync(task1, task1 + " bis");
        await todoPage.CancelEditAsync(task1 + " bis");
        (await todoPage.HasTodoAsync(task1 + " bis")).Should().BeTrue();
        await todoPage.DeleteAsync(task1 + " bis");

        await todoPage.ClickLogoutAsync();
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task DeleteTodo_WhenUndone_RestoresTheTaskInItsPlace()
    {
        var password = _faker.Internet.Password(8) + "aA9!";
        var todoPage = await RegisterLoginUserAsync(_faker.Internet.Email(), password);
        await todoPage.AddItemAsync("first", pressEnter: true);
        await todoPage.AddItemAsync("second", pressEnter: true);
        await todoPage.AddItemAsync("third", pressEnter: true);
        await todoPage.DeleteAsync("second");
        await todoPage.VerifyTitlesAsync("third", "first");
        await todoPage.UndoDeleteAsync("second");
        await todoPage.VerifyTitlesAsync("third", "second", "first");

        await Page.ReloadAsync();
        await todoPage.WaitForReadyAsync();
        await todoPage.VerifyTitlesAsync("third", "second", "first");

        await DeleteUserAsync(todoPage, password);
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task DeleteTodo_WhenNotUndone_HidesTheMessage()
    {
        var password = _faker.Internet.Password(8) + "aA9!";
        var todoPage = await RegisterLoginUserAsync(_faker.Internet.Email(), password);
        await todoPage.AddItemAsync("gone");
        await todoPage.DeleteAsync("gone");
        await todoPage.VerifyUndoExpiresAsync();

        await DeleteUserAsync(todoPage, password);
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task FilterTodo_ByState_ShowsOnlyTheMatchingTasks()
    {
        var password = _faker.Internet.Password(8) + "aA9!";
        var todoPage = await RegisterLoginUserAsync(_faker.Internet.Email(), password);
        await todoPage.AddItemAsync("open task");
        await todoPage.AddItemAsync("done task");
        await todoPage.CompleteAsync("done task");
        await todoPage.FilterAsync("Done");
        await todoPage.VerifyTitlesAsync("done task");
        await todoPage.FilterAsync("Active");
        await todoPage.VerifyTitlesAsync("open task");

        await DeleteUserAsync(todoPage, password);
    }
}
