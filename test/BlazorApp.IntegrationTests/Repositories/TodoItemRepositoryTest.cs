using System;
using System.Threading.Tasks;
using AwesomeAssertions;
using Devpro.TodoList.BlazorApp.Models;
using Devpro.TodoList.BlazorApp.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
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
            await repository.DeleteAsync(todo.UserId, todo.Id);
        }
    }

    [Fact]
    public async Task CreateAsync_WhenIdBelongsToAnotherUser_KeepsTheirTask()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<TodoItemRepository>();
        var todo = new TodoItem { UserId = Guid.NewGuid().ToString(), Title = "owned" };
        await repository.CreateAsync(todo);
        try
        {
            var intruder = new TodoItem { Id = todo.Id, UserId = Guid.NewGuid().ToString(), Title = "taken" };

            var act = () => repository.CreateAsync(intruder);

            await act.Should().ThrowAsync<MongoWriteException>();
            (await repository.FindByIdAsync(todo.UserId, todo.Id)).Title.Should().Be("owned");
        }
        finally
        {
            await repository.DeleteAsync(todo.UserId, todo.Id);
        }
    }

    [Fact]
    public async Task UpdateAsync_WhenTaskBelongsToAnotherUser_LeavesItUnchanged()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<TodoItemRepository>();
        var todo = new TodoItem { UserId = Guid.NewGuid().ToString(), Title = "owned" };
        await repository.CreateAsync(todo);
        try
        {
            await repository.UpdateAsync(new TodoItem { Id = todo.Id, UserId = Guid.NewGuid().ToString(), Title = "changed" });

            (await repository.FindByIdAsync(todo.UserId, todo.Id)).Title.Should().Be("owned");
        }
        finally
        {
            await repository.DeleteAsync(todo.UserId, todo.Id);
        }
    }

    [Fact]
    public async Task DeleteAsync_WhenTaskBelongsToAnotherUser_KeepsIt()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<TodoItemRepository>();
        var todo = new TodoItem { UserId = Guid.NewGuid().ToString(), Title = "owned" };
        await repository.CreateAsync(todo);
        try
        {
            await repository.DeleteAsync(Guid.NewGuid().ToString(), todo.Id);

            (await repository.FindAsync(todo.UserId)).Should().ContainSingle();
        }
        finally
        {
            await repository.DeleteAsync(todo.UserId, todo.Id);
        }
    }

    [Fact]
    public async Task CreateAsync_WhenTitleIsTooLong_SavesNothing()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<TodoItemRepository>();
        var todo = new TodoItem { UserId = Guid.NewGuid().ToString(), Title = new string('a', TodoItem.TitleMaxLength + 1) };

        var act = () => repository.CreateAsync(todo);

        await act.Should().ThrowAsync<ArgumentException>();
        (await repository.FindAsync(todo.UserId)).Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_WhenTitleIsTooLong_LeavesTaskUnchanged()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<TodoItemRepository>();
        var todo = new TodoItem { UserId = Guid.NewGuid().ToString(), Title = "short" };
        await repository.CreateAsync(todo);
        try
        {
            var act = () => repository.UpdateAsync(new TodoItem { Id = todo.Id, UserId = todo.UserId, Title = new string('a', TodoItem.TitleMaxLength + 1) });

            await act.Should().ThrowAsync<ArgumentException>();
            (await repository.FindByIdAsync(todo.UserId, todo.Id)).Title.Should().Be("short");
        }
        finally
        {
            await repository.DeleteAsync(todo.UserId, todo.Id);
        }
    }
}
