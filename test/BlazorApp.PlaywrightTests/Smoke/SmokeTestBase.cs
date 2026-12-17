using System;
using System.Threading.Tasks;
using Bogus;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;
using Xunit;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Smoke;

public abstract class SmokeTestBase(KestrelWebAppFactory<Program> factory)
    : PageTest(), IClassFixture<KestrelWebAppFactory<Program>>
{
    protected readonly Faker _faker = new();

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        Page.SetDefaultTimeout(10_000);
        Page.SetDefaultNavigationTimeout(20_000);
    }

    public async Task TakeScreenshotAsync()
    {
        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = $"failure_{DateTime.Now:yyyyMMdd-HHmmss}.png",
            FullPage = true
        });
    }

    protected string ServerAddress => factory.ServerAddress;

    /// <summary>
    /// Opens the root address, which shows the login page to a visitor.
    /// </summary>
    protected async Task<LoginPage> OpenAppAsync(IPage? page = null)
    {
        var loginPage = new LoginPage(page ?? Page);
        await loginPage.NavigateToAsync(ServerAddress);
        return loginPage;
    }

    protected async Task<LoginPage> RegisterUserAsync(string username, string password)
    {
        var loginPage = await OpenAppAsync();
        var registerPage = await loginPage.OpenRegisterAsync();
        await registerPage.EnterCredentialsAsync(username, password, password);
        var registerConfirmPage = await registerPage.SubmitAndVerifySuccessAsync();
        await registerConfirmPage.ClickConfirmationLinkAsync();
        return await registerConfirmPage.OpenLoginAsync();
    }

    protected async Task<TodoPage> RegisterLoginUserAsync(string username, string password)
    {
        var loginPage = await RegisterUserAsync(username, password);
        await loginPage.EnterCredentialsAsync(username, password);
        return await loginPage.SubmitAndVerifySuccessAsync();
    }

    protected static async Task<LoginPage> DeleteUserAsync(PageBase page, string password)
    {
        var profilePage = await page.OpenUserProfileAsync();
        await profilePage.OpenPersonalDataSectionAsync();
        return await profilePage.ClickAndConfirmDeletionAsync(password);
    }
}
