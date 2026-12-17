using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Aspects;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Microsoft.Playwright;
using Xunit;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Smoke;

public class NavigationSmokeTest(KestrelWebAppFactory<Program> factory)
    : SmokeTestBase(factory)
{
    [Fact]
    [ScreenshotOnFailure]
    public async Task Sidebar_AtRestActiveAndHovered_IsReadable()
    {
        // removes the color transition of the links, so that the final color is the one measured
        await Page.EmulateMediaAsync(new PageEmulateMediaOptions { ReducedMotion = ReducedMotion.Reduce });

        var homePage = await OpenHomePageAsync();
        await homePage.VerifySidebarContrastAsync();
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task Sidebar_OnPhone_OpensFromTheMenuButtonAndClosesOnNavigation()
    {
        await Page.SetViewportSizeAsync(390, 844);

        var homePage = await OpenHomePageAsync();
        await homePage.VerifyMenuCollapsedAsync();
        await homePage.OpenMenuAsync();
        var loginPage = await homePage.OpenLoginAsync();
        await loginPage.VerifyMenuCollapsedAsync();
    }
}
