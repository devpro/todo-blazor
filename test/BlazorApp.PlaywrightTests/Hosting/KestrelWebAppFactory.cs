using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.Identity;
using Devpro.TodoList.BlazorApp.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;

public class KestrelWebAppFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint>
    where TEntryPoint : class
{
    private int _serverPort;

    public KestrelWebAppFactory()
    {
        UseKestrel(options => options.Listen(IPAddress.Loopback, 0));
    }

    /// <summary>
    /// Gets the administrator email of this host, unique so that runs on the same database do not collide.
    /// </summary>
    public string AdminEmail { get; } = $"admin-{Guid.NewGuid():N}@todo.test";

    public string ServerAddress
    {
        get
        {
            EnsureServerStarted();
            return $"http://127.0.0.1:{_serverPort}";
        }
    }

    /// <summary>
    /// Creates an invitation as an administrator would, and returns its token.
    /// </summary>
    public async Task<string> CreateInvitationAsync(string? email = null)
    {
        await using var scope = Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<InvitationRepository>();
        return await repository.CreateAsync("tests", DateTime.UtcNow.AddHours(1), email);
    }

    public async Task DeleteUserAsync(string email)
    {
        await using var scope = Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            await userManager.DeleteAsync(user);
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Admin:Emails:0", AdminEmail);
    }

    private void EnsureServerStarted()
    {
        if (_serverPort != 0) return;

        // starts Kestrel first, so that IServerAddressesFeature exposes the dynamic port
        StartServer();

        var server = Services.GetRequiredService<IServer>();
        var addressesFeature = server.Features.Get<IServerAddressesFeature>();
        var address = addressesFeature?.Addresses.FirstOrDefault()
                      ?? throw new InvalidOperationException("No bound address found.");

        // parses with Uri, because the bound address can be IPv6 such as "http://[::]:51234"
        var uri = new Uri(address);
        _serverPort = uri.Port;
    }
}
