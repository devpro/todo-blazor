using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Pages;

/// <summary>
/// Drives the dialog that the layout shows on every page when the Blazor circuit is lost.
/// </summary>
public class ReconnectModal(IPage page)
{
    // locators

    private ILocator Dialog => page.Locator("#components-reconnect-modal");

    private ILocator Rings => Dialog.Locator(".components-rejoining-animation > div");

    // actions

    /// <summary>
    /// Opens the dialog as the Blazor script does, because Playwright cannot cut a WebSocket that is already open.
    /// </summary>
    public async Task OpenAsync()
    {
        await Dialog.EvaluateAsync("dialog => { dialog.classList.add('components-reconnect-show'); dialog.showModal(); }");
        await Assertions.Expect(Dialog.GetByText("Rejoining the server...")).ToBeVisibleAsync();
    }

    // assertions

    public async Task VerifyAnimatedAsync()
    {
        await Assertions.Expect(Dialog).Not.ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(Rings.First).Not.ToHaveCSSAsync("animation-name", "none");
    }

    public async Task VerifyStillAsync()
    {
        await Assertions.Expect(Dialog).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(Dialog).ToHaveCSSAsync("opacity", "1");
        await Assertions.Expect(Rings.First).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(Rings.First).ToHaveCSSAsync("width", "80px");
    }
}
