using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AwesomeAssertions;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Support;
using Microsoft.Playwright;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;

public abstract class PageBase(IPage page)
{
    // base

    protected IPage Page { get; } = page;

    protected abstract string WebPageTitle { get; }

    // locators

    private ILocator PageHeader => Page.Locator("h1");

    private ILocator AccountMenu => Page.GetByLabel("Account menu");

    private ILocator HomeLink => Page.GetByTestId("home-link");

    private ILocator LoginLink => Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Log in", Exact = true });

    private ILocator UserProfileLink => Page.GetByTestId("user-profile-link");

    private ILocator AdminLink => Page.GetByTestId("admin-link");

    private ILocator LogoutLink => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Log out" });

    // assertions

    public virtual async Task WaitForReadyAsync()
    {
        await Assertions.Expect(Page).ToHaveTitleAsync(WebPageTitle);
        await Assertions.Expect(PageHeader).ToBeVisibleAsync();
    }

    public virtual async Task VerifyPageHeaderAsync(string header)
    {
        await Assertions.Expect(PageHeader).ToHaveTextAsync(header);
    }

    public virtual async Task VerifyPageHeaderAsync(Regex header)
    {
        await Assertions.Expect(PageHeader).ToHaveTextAsync(header);
    }

    public async Task VerifyTopBarFitsAsync()
    {
        await Assertions.Expect(HomeLink).ToBeInViewportAsync(new LocatorAssertionsToBeInViewportOptions { Ratio = 1 });
        await Assertions.Expect(LoginLink).ToBeInViewportAsync(new LocatorAssertionsToBeInViewportOptions { Ratio = 1 });
    }

    public async Task VerifyThemeAsync(string theme)
    {
        await Assertions.Expect(Page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", theme);
    }

    /// <summary>
    /// Verifies the links against the 4.5 ratio WCAG AA asks for normal text.
    /// </summary>
    public async Task VerifyTopBarContrastAsync()
    {
        const double MinimumRatio = 4.5;

        (await HomeLink.GetContrastRatioAsync()).Should().BeGreaterThanOrEqualTo(MinimumRatio, "the home link is text");
        (await LoginLink.GetContrastRatioAsync()).Should().BeGreaterThanOrEqualTo(MinimumRatio, "a link at rest is text");
        await LoginLink.HoverAsync();
        (await LoginLink.GetContrastRatioAsync()).Should().BeGreaterThanOrEqualTo(MinimumRatio, "a hovered link is text");
    }

    // actions

    public async Task ToggleAccountMenuAsync() => await AccountMenu.ClickAsync();

    public async Task SelectThemeAsync(string name)
    {
        var button = Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = name, Exact = true });
        await AccountMenu.ClickAsync();
        await button.ClickAsync();
        await Assertions.Expect(button).ToHaveAttributeAsync("aria-pressed", "true");
        await AccountMenu.ClickAsync();
    }

    public async Task<LoginPage> OpenLoginAsync()
    {
        await LoginLink.ClickAsync();
        var loginPage = new LoginPage(Page);
        await loginPage.WaitForReadyAsync();
        return loginPage;
    }

    public async Task<UserProfilePage> OpenUserProfileAsync()
    {
        await AccountMenu.ClickAsync();
        await UserProfileLink.ClickAsync();
        var userProfilePage = new UserProfilePage(Page);
        await userProfilePage.WaitForReadyAsync();
        return userProfilePage;
    }

    public async Task<AdminPage> OpenAdminAsync()
    {
        await AccountMenu.ClickAsync();
        await AdminLink.ClickAsync();
        var adminPage = new AdminPage(Page);
        await adminPage.WaitForReadyAsync();
        return adminPage;
    }

    public async Task VerifyNoAdminLinkAsync()
    {
        await AccountMenu.ClickAsync();
        await Assertions.Expect(UserProfileLink).ToBeVisibleAsync();
        await Assertions.Expect(AdminLink).ToHaveCountAsync(0);
        await AccountMenu.ClickAsync();
    }

    public async Task<LoginPage> ClickLogoutAsync()
    {
        await AccountMenu.ClickAsync();
        await LogoutLink.ClickAsync();
        var loginPage = new LoginPage(Page);
        await loginPage.WaitForReadyAsync();
        return loginPage;
    }

    public async Task<TodoPage> OpenTodoAsync()
    {
        await HomeLink.ClickAsync();
        var todoPage = new TodoPage(Page);
        await todoPage.WaitForReadyAsync();
        return todoPage;
    }
}
