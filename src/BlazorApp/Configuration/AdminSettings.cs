namespace Devpro.TodoList.BlazorApp.Configuration;

/// <summary>
/// Reads the administrator emails from <c>Admin:Emails</c>.
/// The setting is optional, because an application with no administrator still serves its users.
/// </summary>
public class AdminSettings(IConfiguration configuration)
{
    // reads the list at each check, so that a changed setting applies without a restart
    public bool IsAdmin(string? email) =>
        !string.IsNullOrWhiteSpace(email)
        && (configuration.GetSection("Admin:Emails").Get<string[]>() ?? [])
            .Contains(email.Trim(), StringComparer.OrdinalIgnoreCase);
}
