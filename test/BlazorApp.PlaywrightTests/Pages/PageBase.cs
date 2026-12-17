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

    private ILocator MenuButton => Page.GetByTitle("Navigation menu");

    private ILocator HomeLink => Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Home" });

    private ILocator TodoLink => Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Todo" });

    private ILocator LoginLink => Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Login" });

    private ILocator RegisterLink => Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Register", Exact = true });

    private ILocator UserProfileLink => Page.GetByTestId("user-profile-link");

    private ILocator LogoutLink => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Logout" });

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

    public async Task VerifyMenuCollapsedAsync()
    {
        await Assertions.Expect(MenuButton).ToBeVisibleAsync();
        await Assertions.Expect(HomeLink).ToBeHiddenAsync();
    }

    /// <summary>
    /// Verifies the links against the 4.5 ratio WCAG AA asks for normal text, Home being the active one.
    /// </summary>
    public async Task VerifySidebarContrastAsync()
    {
        const double MinimumRatio = 4.5;

        await Assertions.Expect(HomeLink).ToContainClassAsync("active");
        (await HomeLink.GetContrastRatioAsync()).Should().BeGreaterThanOrEqualTo(MinimumRatio, "the active link is text");
        (await LoginLink.GetContrastRatioAsync()).Should().BeGreaterThanOrEqualTo(MinimumRatio, "a link at rest is text");
        await LoginLink.HoverAsync();
        (await LoginLink.GetContrastRatioAsync()).Should().BeGreaterThanOrEqualTo(MinimumRatio, "a hovered link is text");
    }

    // actions

    public async Task OpenMenuAsync()
    {
        await MenuButton.ClickAsync();
        await Assertions.Expect(HomeLink).ToBeVisibleAsync();
    }

    public async Task<HomePage> OpenHomeAsync()
    {
        await HomeLink.ClickAsync();
        var homePage = new HomePage(Page);
        await homePage.WaitForReadyAsync();
        return homePage;
    }

    public async Task<LoginPage> OpenLoginAsync()
    {
        await LoginLink.ClickAsync();
        var loginPage = new LoginPage(Page);
        await loginPage.WaitForReadyAsync();
        return loginPage;
    }

    public async Task<RegisterPage> OpenRegisterAsync()
    {
        await RegisterLink.ClickAsync();
        var registerPage = new RegisterPage(Page);
        await registerPage.WaitForReadyAsync();
        return registerPage;
    }

    public async Task<UserProfilePage> OpenUserProfileAsync()
    {
        await UserProfileLink.ClickAsync();
        var userProfilePage = new UserProfilePage(Page);
        await userProfilePage.WaitForReadyAsync();
        return userProfilePage;
    }

    public async Task<HomePage> ClickLogoutAsync()
    {
        await LogoutLink.ClickAsync();
        var homePage = new HomePage(Page);
        await homePage.WaitForReadyAsync();
        return homePage;
    }

    public async Task<LoginPage> ClickLogoutFromAuthorizedAsync()
    {
        await LogoutLink.ClickAsync();
        var loginPage = new LoginPage(Page);
        await loginPage.WaitForReadyAsync();
        return loginPage;
    }

    public async Task<TodoPage> OpenTodoAsync()
    {
        await TodoLink.ClickAsync();
        var todoPage = new TodoPage(Page);
        await todoPage.WaitForReadyAsync();
        return todoPage;
    }
}
