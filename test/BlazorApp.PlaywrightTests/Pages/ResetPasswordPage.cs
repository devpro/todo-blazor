using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;

public class ResetPasswordPage(IPage page) : PageBase(page)
{
    // base

    protected override string WebPageTitle => "Reset password";

    // locators

    private ILocator EmailInput => Page.GetByLabel("Email");

    private ILocator PasswordInput => Page.GetByLabel("Password", new PageGetByLabelOptions { Exact = true });

    private ILocator PasswordConfirmationInput => Page.GetByLabel("Confirm password");

    private ILocator ResetButton => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Reset" });

    // actions

    public async Task NavigateToAsync(string link)
    {
        await Page.GotoAsync(link);
        await WaitForReadyAsync();
    }

    public async Task ResetAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
        await PasswordConfirmationInput.FillAsync(password);
        await ResetButton.ClickAsync();
        await Assertions.Expect(Page).ToHaveTitleAsync("Reset password confirmation");
    }
}
