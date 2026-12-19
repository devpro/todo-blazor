using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.IntegrationTests.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Devpro.TodoList.BlazorApp.IntegrationTests.Resources;

[Trait("Category", "IntegrationTests")]
public class HealthCheckResourceTest(WebApplicationFactory<Program> factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    [Trait("Mode", "Readonly")]
    public async Task HealthCheckResource_Get_ReturnsOk()
    {
        var client = CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        await response.CheckResponseAndGetContent(System.Net.HttpStatusCode.OK, "text/plain", "Healthy");
    }
}
