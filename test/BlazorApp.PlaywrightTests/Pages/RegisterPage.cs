using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;

public class RegisterPage(IPage page) : PageBase(page)
{
    // base

    protected override string WebPageTitle => "Register";

    // locators

    private ILocator EmailInput => Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Email" });

    private ILocator PasswordInput => Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Password", Exact = true });

    private ILocator PasswordConfirmationInput => Page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Confirm Password" });

    private ILocator RegisterButton => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Register" });

    private ILocator InvitationNeeded => Page.GetByTestId("invitation-needed");

    private ILocator ErrorMessage => Page.Locator(".alert-danger");

    // actions

    /// <summary>
    /// Opens the link of an invitation, or the page alone when <paramref name="invite"/> is null.
    /// </summary>
    public async Task NavigateToAsync(string serverAddress, string? invite)
    {
        var query = invite is null ? string.Empty : "?invite=" + Uri.EscapeDataString(invite);
        await Page.GotoAsync($"{serverAddress}/Account/Register{query}");
        await WaitForReadyAsync();
    }

    public async Task EnterCredentialsAsync(string username, string password, string passwordConfirmation)
    {
        await EmailInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await PasswordConfirmationInput.FillAsync(passwordConfirmation);
    }

    public async Task SubmitAndVerifyFailureAsync(string message)
    {
        await RegisterButton.ClickAsync();
        await Assertions.Expect(ErrorMessage).ToHaveTextAsync(message);
    }

    public async Task<TodoPage> SubmitAndVerifySuccessAsync()
    {
        await RegisterButton.ClickAsync();
        var todoPage = new TodoPage(Page);
        await todoPage.WaitForReadyAsync();
        return todoPage;
    }

    // assertions

    public async Task VerifyInvitationNeededAsync()
    {
        await Assertions.Expect(InvitationNeeded).ToBeVisibleAsync();
        await Assertions.Expect(RegisterButton).ToHaveCountAsync(0);
    }
}
