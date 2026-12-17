using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AwesomeAssertions;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Support;
using Microsoft.Playwright;
using Xunit;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Smoke;

/// <summary>
/// Captures every page at several resolutions and in both themes, for a visual review after a UI change.
/// Compares no image: the only check is that no page scrolls sideways.
/// Runs only when <c>E2E_SCREENSHOT_CHECK</c> is <c>true</c>.
/// </summary>
public class ScreenshotTest(KestrelWebAppFactory<Program> factory)
    : SmokeTestBase(factory), IClassFixture<KestrelWebAppFactory<Program>>
{
    private static readonly (string Name, int Width, int Height, bool IsTouch)[] s_viewports =
    [
        ("phone", 390, 844, true),
        ("tablet", 820, 1180, true),
        ("laptop", 1280, 900, false),
        ("large", 2560, 1440, false)
    ];

    private static readonly (string Route, string Name)[] s_anonymousRoutes =
    [
        ("/Account/Register", "register"),
        ("/Account/ForgotPassword", "forgot-password"),
        ("/Account/ForgotPasswordConfirmation", "forgot-password-confirmation"),
        ("/Account/ResendEmailConfirmation", "resend-email-confirmation"),
        ("/Account/ResetPassword?code=Y29kZQ", "reset-password"),
        ("/Account/ResetPasswordConfirmation", "reset-password-confirmation"),
        ("/Account/InvalidPasswordReset", "invalid-password-reset"),
        ("/Account/InvalidUser", "invalid-user"),
        ("/Account/Lockout", "lockout"),
        ("/Account/AccessDenied", "access-denied"),
        ("/not-found", "not-found"),
        ("/Error", "error")
    ];

    private static readonly (string Route, string Name)[] s_accountRoutes =
    [
        ("/Account/Manage", "account-profile"),
        ("/Account/Manage/Email", "account-email"),
        ("/Account/Manage/ChangePassword", "account-password"),
        ("/Account/Manage/PersonalData", "account-personal-data"),
        ("/Account/Manage/DeletePersonalData", "account-delete")
    ];

    private readonly List<string> _overflowingPages = [];

    public static TheoryData<string, ColorScheme> Cases
    {
        get
        {
            var cases = new TheoryData<string, ColorScheme>();
            foreach (var viewport in s_viewports)
            {
                cases.Add(viewport.Name, ColorScheme.Light);
                cases.Add(viewport.Name, ColorScheme.Dark);
            }

            return cases;
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task EveryPage_AtEachResolution_IsCaptured(string viewportName, ColorScheme colorScheme)
    {
        Assert.SkipUnless(End2EndConfiguration.ScreenshotCheck, "E2E_SCREENSHOT_CHECK is not true: the capture for a visual review is optional");
        Directory.CreateDirectory(End2EndConfiguration.ScreenshotDirectory);

        var (_, width, height, isTouch) = System.Array.Find(s_viewports, v => v.Name == viewportName);
        var context = await NewContext(new BrowserNewContextOptions
        {
            BaseURL = ServerAddress,
            ViewportSize = new ViewportSize { Width = width, Height = height },
            IsMobile = isTouch,
            HasTouch = isTouch,
            ColorScheme = colorScheme,
            ReducedMotion = ReducedMotion.Reduce
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(10_000);
        var suffix = $"{viewportName}-{colorScheme.ToString().ToLowerInvariant()}";

        await CaptureAnonymousPagesAsync(page, suffix);

        var email = _faker.Internet.Email();
        var password = _faker.Internet.Password(8) + "aA9!";
        var todoPage = await RegisterLoginAsync(page, email, password, suffix);
        await CaptureTodoPageAsync(page, todoPage, suffix);
        foreach (var (route, name) in s_accountRoutes)
        {
            await CaptureRouteAsync(page, route, name, suffix);
        }

        await DeleteUserAsync(todoPage, password);

        _overflowingPages.Should().BeEmpty("a page never scrolls sideways");
    }

    private async Task CaptureAnonymousPagesAsync(IPage page, string suffix)
    {
        foreach (var (route, name) in s_anonymousRoutes)
        {
            await CaptureRouteAsync(page, route, name, suffix);
        }

        var loginPage = await OpenAppAsync(page);
        await CaptureAsync(page, "login", suffix);
        await loginPage.EnterCredentialsAsync(_faker.Internet.Email(), "unknown");
        await loginPage.SubmitAndVerifyFailureAsync("Error: Invalid login attempt.");
        await CaptureAsync(page, "login-error", suffix);
    }

    private async Task<TodoPage> RegisterLoginAsync(IPage page, string email, string password, string suffix)
    {
        var registerPage = await new LoginPage(page).OpenRegisterAsync();
        await registerPage.EnterCredentialsAsync(email, password, password);
        var registerConfirmPage = await registerPage.SubmitAndVerifySuccessAsync();
        await CaptureAsync(page, "register-confirmation", suffix);
        await registerConfirmPage.ClickConfirmationLinkAsync();
        await Assertions.Expect(page).ToHaveTitleAsync("Confirm email");
        await CaptureAsync(page, "confirm-email", suffix);
        var loginPage = await registerConfirmPage.OpenLoginAsync();
        await loginPage.EnterCredentialsAsync(email, password);
        return await loginPage.SubmitAndVerifySuccessAsync();
    }

    private async Task CaptureTodoPageAsync(IPage page, TodoPage todoPage, string suffix)
    {
        await CaptureAsync(page, "todo-empty", suffix);

        string[] titles =
        [
            "Send the March invoice",
            "Water the plants",
            "Compare home insurance quotes, then cancel the old contract before the end of the month",
            "https://example.com/" + new string('x', 90),
            "Renew the library card",
            "Book the train to Lyon"
        ];
        foreach (var title in titles)
        {
            await todoPage.AddItemAsync(title);
        }

        await todoPage.CompleteAsync(titles[0]);
        await todoPage.CompleteAsync(titles[1]);
        await todoPage.OpenCompletedAsync(titles[0]);
        await CaptureAsync(page, "todo", suffix);

        await todoPage.StartEditAsync(titles[2]);
        await CaptureAsync(page, "todo-edit", suffix);
        await page.Keyboard.PressAsync("Escape");

        await todoPage.DeleteAsync(titles[4]);
        await CaptureAsync(page, "todo-undo", suffix);

        await todoPage.ToggleAccountMenuAsync();
        await CaptureAsync(page, "account-menu", suffix);
        await todoPage.ToggleAccountMenuAsync();
    }

    private async Task CaptureRouteAsync(IPage page, string route, string name, string suffix)
    {
        await page.GotoAsync(route);
        await Assertions.Expect(page.Locator("h1")).ToBeVisibleAsync();
        await CaptureAsync(page, name, suffix);
    }

    private async Task CaptureAsync(IPage page, string name, string suffix)
    {
        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(End2EndConfiguration.ScreenshotDirectory, $"{name}-{suffix}.png"),
            FullPage = true
        });

        if (await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth > document.documentElement.clientWidth"))
        {
            _overflowingPages.Add($"{name}-{suffix}");
        }
    }
}
