using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Aspects;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;
using Microsoft.Playwright;
using Xunit;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Smoke;

public class AdminSmokeTest(KestrelWebAppFactory<Program> factory)
    : SmokeTestBase(factory), IClassFixture<KestrelWebAppFactory<Program>>
{
    private readonly string _adminPassword = $"Admin-{System.Guid.NewGuid():N}aA9!";

    [Fact]
    [ScreenshotOnFailure]
    public async Task Register_WithoutInvitation_IsRefused()
    {
        var registerPage = new RegisterPage(Page);

        await registerPage.NavigateToAsync(ServerAddress, invite: null);
        await registerPage.VerifyInvitationNeededAsync();

        await registerPage.NavigateToAsync(ServerAddress, "not-a-token");
        await registerPage.VerifyInvitationNeededAsync();
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task Register_WithAnOpenInvitationAndTheAdministratorEmail_IsRefused()
    {
        var registerPage = new RegisterPage(Page);
        await registerPage.NavigateToAsync(ServerAddress, await Factory.CreateInvitationAsync());

        await registerPage.EnterCredentialsAsync(Factory.AdminEmail, _adminPassword, _adminPassword);
        await registerPage.SubmitAndVerifyFailureAsync("Error: This invitation cannot be used with this email.");
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task InvitationLink_FromTheAdministrator_RegistersOnePerson()
    {
        var email = _faker.Internet.Email();
        var password = _faker.Internet.Password(8) + "aA9!";
        try
        {
            var adminPage = await OpenAdminAsync();
            var link = await adminPage.CreateInvitationLinkAsync();
            await adminPage.ClickLogoutAsync();

            var registerPage = new RegisterPage(Page);
            await Page.GotoAsync(link);
            await registerPage.WaitForReadyAsync();
            await registerPage.EnterCredentialsAsync(email, password, password);
            var todoPage = await registerPage.SubmitAndVerifySuccessAsync();
            await todoPage.VerifyNoAdminLinkAsync();
            await todoPage.ClickLogoutAsync();

            await Page.GotoAsync(link);
            await registerPage.VerifyInvitationNeededAsync();
        }
        finally
        {
            await Factory.DeleteUserAsync(email);
            await Factory.DeleteUserAsync(Factory.AdminEmail);
        }
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task ResetLink_FromTheAdministrator_SetsANewPassword()
    {
        var email = _faker.Internet.Email();
        var password = _faker.Internet.Password(8) + "aA9!";
        try
        {
            var todoPage = await RegisterLoginUserAsync(email, password);
            await todoPage.ClickLogoutAsync();

            var adminPage = await OpenAdminAsync();
            await adminPage.CreateResetLinkAndVerifyFailureAsync(_faker.Internet.Email(), "No user has this email.");
            var link = await adminPage.CreateResetLinkAsync(email);
            await adminPage.ClickLogoutAsync();

            var resetPasswordPage = new ResetPasswordPage(Page);
            await resetPasswordPage.NavigateToAsync(link);
            await resetPasswordPage.ResetAsync(email, password + "o");

            var loginPage = await OpenAppAsync();
            await loginPage.EnterCredentialsAsync(email, password + "o");
            await loginPage.SubmitAndVerifySuccessAsync();
        }
        finally
        {
            await Factory.DeleteUserAsync(email);
            await Factory.DeleteUserAsync(Factory.AdminEmail);
        }
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task Administration_ForAUserWhoIsNotAdministrator_IsDenied()
    {
        var password = _faker.Internet.Password(8) + "aA9!";
        var todoPage = await RegisterLoginUserAsync(_faker.Internet.Email(), password);

        await todoPage.VerifyNoAdminLinkAsync();
        await Page.GotoAsync(ServerAddress + "/admin");
        await Assertions.Expect(Page).ToHaveTitleAsync("Access denied");

        await DeleteUserAsync(todoPage, password);
    }

    // registers the administrator, because each test removes them at its end
    private async Task<AdminPage> OpenAdminAsync()
    {
        var todoPage = await RegisterLoginUserAsync(Factory.AdminEmail, _adminPassword);
        return await todoPage.OpenAdminAsync();
    }
}
