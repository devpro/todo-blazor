using System.Threading.Tasks;
using AwesomeAssertions;
using Devpro.TodoList.BlazorApp.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Devpro.TodoList.BlazorApp.IntegrationTests.Identity;

[Trait("Category", "IntegrationTests")]
public class ApplicationDbContextTest(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("Development", true)]
    [InlineData("Production", false)]
    public async Task Options_InEnvironment_LogSensitiveDataOnlyInDevelopment(string environment, bool isExpected)
    {
        // gives the connection string here, because only the development settings file has one
        await using var app = factory.WithWebHostBuilder(builder => builder
            .UseEnvironment(environment)
            .UseSetting("DatabaseSettings:ConnectionString", "mongodb://localhost:27017"));
        await using var scope = app.Services.CreateAsyncScope();

        var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>();

        options.FindExtension<CoreOptionsExtension>()!.IsSensitiveDataLoggingEnabled.Should().Be(isExpected);
    }
}
