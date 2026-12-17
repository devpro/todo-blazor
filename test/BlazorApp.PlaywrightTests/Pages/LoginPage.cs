using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;

public class LoginPage(IPage page) : PageBase(page)
{
    // base

    protected override string WebPageTitle => "Log in";

    // locators

    private ILocator EmailInput => Page.GetByLabel("Email");

    private ILocator PasswordInput => Page.GetByLabel("Password");

    private ILocator LoginButton => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Log in" });

    private ILocator ErrorMessage => Page.Locator(".alert-danger");

    private ILocator ResendEmailConfirmationLink => Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Resend email confirmation" });

    private ILocator ForgotPasswordLink => Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Forgot your password?" });

    // actions

    public async Task NavigateToAsync(string address)
    {
        await Page.GotoAsync(address);
        await WaitForReadyAsync();
    }

    public async Task EnterCredentialsAsync(string username, string password)
    {
        await EmailInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
    }

    public async Task SubmitAndVerifyFailureAsync(string message)
    {
        await LoginButton.ClickAsync();
        await Assertions.Expect(ErrorMessage).ToBeVisibleAsync();
        await Assertions.Expect(ErrorMessage).ToHaveTextAsync(message);
    }

    public async Task<TodoPage> SubmitAndVerifySuccessAsync()
    {
        await LoginButton.ClickAsync();
        await Assertions.Expect(ErrorMessage).ToBeHiddenAsync();
        var todoPage = new TodoPage(Page);
        await todoPage.WaitForReadyAsync();
        return todoPage;
    }

    public async Task<ResendEmailConfirmationPage> OpenResendEmailConfirmationPage()
    {
        await ResendEmailConfirmationLink.ClickAsync();
        var resendEmailConfirmationPage = new ResendEmailConfirmationPage(Page);
        await resendEmailConfirmationPage.WaitForReadyAsync();
        return resendEmailConfirmationPage;
    }

    public async Task<ForgotPasswordPage> OpenForgotPasswordPage()
    {
        await ForgotPasswordLink.ClickAsync();
        var forgotPasswordPage = new ForgotPasswordPage(Page);
        await forgotPasswordPage.WaitForReadyAsync();
        return forgotPasswordPage;
    }
}
