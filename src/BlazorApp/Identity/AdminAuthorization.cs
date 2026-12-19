using Microsoft.AspNetCore.Authorization;

namespace Devpro.TodoList.BlazorApp.Identity;

public static class AdminPolicy
{
    public const string Name = "Admin";
}

internal sealed class AdminRequirement : IAuthorizationRequirement;

// checks the user name, because registration sets it to the email
internal sealed class AdminAuthorizationHandler(AdminSettings adminSettings) : AuthorizationHandler<AdminRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AdminRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated == true && adminSettings.IsAdmin(context.User.Identity.Name))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
