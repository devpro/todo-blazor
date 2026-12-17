using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;

public class AdminPage(IPage page) : PageBase(page)
{
    // base

    protected override string WebPageTitle => "Administration";

    // locators

    private ILocator CreateInvitationButton => Page.GetByTestId("create-invitation");

    private ILocator InvitationLink => Page.GetByTestId("invitation-link");

    private ILocator ResetEmailInput => Page.GetByTestId("reset-email");

    private ILocator CreateResetLinkButton => Page.GetByTestId("create-reset-link");

    private ILocator ResetLink => Page.GetByTestId("reset-link");

    private ILocator ErrorMessage => Page.GetByRole(AriaRole.Alert);

    // assertions

    // waits for the circuit, because the prerendered buttons do not react
    public override async Task WaitForReadyAsync()
    {
        await base.WaitForReadyAsync();
        await Assertions.Expect(CreateInvitationButton).ToBeEnabledAsync();
    }

    // actions

    public async Task<string> CreateInvitationLinkAsync()
    {
        await CreateInvitationButton.ClickAsync();
        await Assertions.Expect(InvitationLink).ToBeVisibleAsync();
        return await InvitationLink.InputValueAsync();
    }

    public async Task<string> CreateResetLinkAsync(string email)
    {
        await ResetEmailInput.FillAsync(email);
        await CreateResetLinkButton.ClickAsync();
        await Assertions.Expect(ResetLink).ToBeVisibleAsync();
        return await ResetLink.InputValueAsync();
    }

    public async Task CreateResetLinkAndVerifyFailureAsync(string email, string message)
    {
        await ResetEmailInput.FillAsync(email);
        await CreateResetLinkButton.ClickAsync();
        await Assertions.Expect(ErrorMessage).ToHaveTextAsync(message);
    }
}
