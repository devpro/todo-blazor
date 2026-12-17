using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Aspects;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;
using Microsoft.Playwright;
using Xunit;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Smoke;

public class NavigationSmokeTest(KestrelWebAppFactory<Program> factory)
    : SmokeTestBase(factory), IClassFixture<KestrelWebAppFactory<Program>>
{
    [Theory]
    [InlineData(ColorScheme.Light, "light")]
    [InlineData(ColorScheme.Dark, "dark")]
    [ScreenshotOnFailure]
    public async Task TopBar_InBothSystemThemes_IsReadable(ColorScheme colorScheme, string expectedTheme)
    {
        // removes the color transition of the links, so that the final color is the one measured
        await Page.EmulateMediaAsync(new PageEmulateMediaOptions { ReducedMotion = ReducedMotion.Reduce, ColorScheme = colorScheme });

        var loginPage = await OpenAppAsync();
        await loginPage.VerifyThemeAsync(expectedTheme);
        await loginPage.VerifyTopBarContrastAsync();
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task TopBar_OnPhone_ShowsEveryLink()
    {
        await Page.SetViewportSizeAsync(390, 844);

        var loginPage = await OpenAppAsync();
        await loginPage.VerifyTopBarFitsAsync();
        var registerPage = new RegisterPage(Page);
        await registerPage.NavigateToAsync(ServerAddress, invite: null);
        await registerPage.VerifyTopBarFitsAsync();
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task Theme_WhenSelected_SurvivesNavigationAndReload()
    {
        await Page.EmulateMediaAsync(new PageEmulateMediaOptions { ColorScheme = ColorScheme.Light });
        var password = _faker.Internet.Password(8) + "aA9!";

        var todoPage = await RegisterLoginUserAsync(_faker.Internet.Email(), password);
        await todoPage.VerifyThemeAsync("light");
        await todoPage.SelectThemeAsync("Dark");
        await todoPage.VerifyThemeAsync("dark");

        var profilePage = await todoPage.OpenUserProfileAsync();
        await profilePage.VerifyThemeAsync("dark");
        await profilePage.OpenTodoAsync();
        await todoPage.VerifyThemeAsync("dark");
        await Page.ReloadAsync();
        await todoPage.WaitForReadyAsync();
        await todoPage.VerifyThemeAsync("dark");

        await DeleteUserAsync(todoPage, password);
    }
}
