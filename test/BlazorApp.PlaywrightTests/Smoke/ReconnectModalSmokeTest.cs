using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Aspects;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;
using Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;
using Microsoft.Playwright;
using Xunit;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Smoke;

public class ReconnectModalSmokeTest(KestrelWebAppFactory<Program> factory)
    : SmokeTestBase(factory), IClassFixture<KestrelWebAppFactory<Program>>
{
    [Fact]
    [ScreenshotOnFailure]
    public async Task ReconnectModal_WithoutMotionPreference_IsAnimated()
    {
        await Page.EmulateMediaAsync(new PageEmulateMediaOptions { ReducedMotion = ReducedMotion.NoPreference });
        await OpenAppAsync();

        var reconnectModal = new ReconnectModal(Page);
        await reconnectModal.OpenAsync();
        await reconnectModal.VerifyAnimatedAsync();
    }

    [Fact]
    [ScreenshotOnFailure]
    public async Task ReconnectModal_WithReducedMotion_IsStillAndVisible()
    {
        await Page.EmulateMediaAsync(new PageEmulateMediaOptions { ReducedMotion = ReducedMotion.Reduce });
        await OpenAppAsync();

        var reconnectModal = new ReconnectModal(Page);
        await reconnectModal.OpenAsync();
        await reconnectModal.VerifyStillAsync();
    }
}
