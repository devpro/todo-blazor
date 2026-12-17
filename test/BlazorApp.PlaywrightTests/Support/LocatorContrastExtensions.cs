using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Support;

public static class LocatorContrastExtensions
{
    /// <summary>
    /// Computes the WCAG contrast ratio between the text of an element and what is painted behind it.
    /// Blends the transparent backgrounds of the ancestors, which a static analysis cannot do.
    /// </summary>
    public static Task<double> GetContrastRatioAsync(this ILocator locator)
    {
        return locator.EvaluateAsync<double>(
            """
            element => {
              const parse = value => {
                const [r, g, b, a = 1] = value.match(/[\d.]+/g).map(Number);
                return { rgb: [r, g, b], a };
              };
              const blend = (top, bottom) => top.rgb.map((c, i) => c * top.a + bottom[i] * (1 - top.a));
              const luminance = rgb => {
                const [r, g, b] = rgb.map(c => c / 255).map(c => c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4);
                return 0.2126 * r + 0.7152 * g + 0.0722 * b;
              };

              const layers = [];
              for (let node = element; node; node = node.parentElement) {
                const style = getComputedStyle(node);
                const layer = parse(style.backgroundColor);
                layers.push(layer);
                if (layer.a === 1) break;
                if (style.backgroundImage !== 'none') throw new Error('An image is behind the text, so its contrast is unknown');
              }
              const background = layers.reduceRight((bottom, layer) => blend(layer, bottom), [255, 255, 255]);
              const text = blend(parse(getComputedStyle(element).color), background);

              const [light, dark] = [luminance(text), luminance(background)].sort((x, y) => y - x);
              return (light + 0.05) / (dark + 0.05);
            }
            """);
    }
}
