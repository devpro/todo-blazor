using System;
using System.IO;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Support;

/// <summary>
/// Options of the browser tests, read from the environment variables that CONTRIBUTING.md lists.
/// </summary>
public static class End2EndConfiguration
{
    /// <summary>
    /// Enables <see cref="Smoke.ScreenshotTest"/>, off by default because it is slow and its output is for a human review.
    /// </summary>
    public static bool ScreenshotCheck => bool.TryParse(Environment.GetEnvironmentVariable("E2E_SCREENSHOT_CHECK"), out var isEnabled) && isEnabled;

    public static string ScreenshotDirectory
    {
        get
        {
            var directory = Environment.GetEnvironmentVariable("E2E_SCREENSHOT_DIR");
            return string.IsNullOrWhiteSpace(directory) ? Path.Combine(AppContext.BaseDirectory, "screenshots") : directory;
        }
    }
}
