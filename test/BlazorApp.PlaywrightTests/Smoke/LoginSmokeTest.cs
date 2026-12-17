using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.Identity;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Aspects;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Smoke;

public class LoginSmokeTest(KestrelWebAppFactory<Program> factory)
    : SmokeTestBase(factory), IClassFixture<KestrelWebAppFactory<Program>>
{
    private readonly KestrelWebAppFactory<Program> _factory = factory;

    [Fact]
    [ScreenshotOnFailure]
    public async Task Login_WithUnknownCredentials_Fails()
    {
        var userInfo = new { Email = _faker.Internet.Email(), Password = _faker.Internet.Password(8) + "aA9!" };

        var loginPage = await OpenAppAsync();
        await loginPage.VerifyPageHeaderAsync("Log in");
        await loginPage.EnterCredentialsAsync(userInfo.Email, userInfo.Password);
        await loginPage.SubmitAndVerifyFailureAsync("Error: Invalid login attempt.");
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task LoginAfterRegister_WithValidCredentials_Succeeds()
    {
        var userInfo = new { Email = _faker.Internet.Email(), Password = _faker.Internet.Password(8) + "aA9!" };

        var todoPage = await RegisterLoginUserAsync(userInfo.Email, userInfo.Password);
        var loginPage = await todoPage.ClickLogoutAsync();

        await loginPage.EnterCredentialsAsync(userInfo.Email, userInfo.Password);
        todoPage = await loginPage.SubmitAndVerifySuccessAsync();
        await todoPage.VerifyPageHeaderAsync("My tasks");

        await DeleteUserAsync(todoPage, userInfo.Password);
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task OpenApp_WithTheSessionOfADeletedUser_ShowsTheLoginPage()
    {
        var email = _faker.Internet.Email();
        await RegisterLoginUserAsync(email, _faker.Internet.Password(8) + "aA9!");

        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.FindByEmailAsync(email);
            await userManager.DeleteAsync(user!);
        }

        await new LoginPage(Page).NavigateToAsync(ServerAddress);
    }
}
