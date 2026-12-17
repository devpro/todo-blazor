using System;
using System.Threading.Tasks;
using AwesomeAssertions;
using Devpro.TodoList.BlazorApp.Models;
using Devpro.TodoList.BlazorApp.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Devpro.TodoList.BlazorApp.IntegrationTests.Repositories;

[Trait("Category", "IntegrationTests")]
public class TodoItemRepositoryTest(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task CreateAsync_WhenRepeatedAfterALostAnswer_KeepsOneTask()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<TodoItemRepository>();
        var todo = new TodoItem { UserId = Guid.NewGuid().ToString(), Title = "saved once" };

        await repository.CreateAsync(todo);
        try
        {
            await repository.CreateAsync(todo);

            var todos = await repository.FindAsync(todo.UserId);
            todos.Should().ContainSingle().Which.Id.Should().Be(todo.Id).And.NotBeEmpty();
        }
        finally
        {
            await repository.DeleteAsync(todo.Id);
        }
    }
}
