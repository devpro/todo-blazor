using System;
using System.Net.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Devpro.TodoList.BlazorApp.IntegrationTests;

/// <summary>
/// Provides an in-process HTTP client for integration tests, following https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests.
/// </summary>
public abstract class IntegrationTestBase(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    protected HttpClient CreateClient(Action<IWebHostBuilder>? builderConfiguration = null)
    {
        return (builderConfiguration == null) ? factory.CreateClient()
            : factory.WithWebHostBuilder(builderConfiguration).CreateClient();
    }
}
