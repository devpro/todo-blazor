using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Devpro.TodoList.BlazorApp.Models;
using Devpro.TodoList.BlazorApp.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace Devpro.TodoList.BlazorApp.PlaywrightTests.Hosting;

/// <summary>
/// Hosts the application with a todo repository that fails on demand, while the login keeps its database.
/// </summary>
public class FaultyDatabaseWebAppFactory : KestrelWebAppFactory<Program>
{
    private readonly FaultSwitch _faultSwitch = new();

    public bool IsFailing
    {
        get => _faultSwitch.IsOn;
        set => _faultSwitch.IsOn = value;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(_faultSwitch);
            services.AddScoped<TodoItemRepository, FaultyTodoItemRepository>();
        });
    }

    private sealed class FaultSwitch
    {
        private volatile bool _isOn;

        public bool IsOn
        {
            get => _isOn;
            set => _isOn = value;
        }

        public void ThrowIfOn()
        {
            if (IsOn)
            {
                throw new TimeoutException("The database does not answer");
            }
        }
    }

    private sealed class FaultyTodoItemRepository(IMongoDatabase mongoDatabase, ILogger<TodoItemRepository> logger, FaultSwitch faultSwitch)
        : TodoItemRepository(mongoDatabase, logger)
    {
        public override Task<List<TodoItem>> FindAsync(string userId)
        {
            faultSwitch.ThrowIfOn();
            return base.FindAsync(userId);
        }

        public override Task CreateAsync(TodoItem todo)
        {
            faultSwitch.ThrowIfOn();
            return base.CreateAsync(todo);
        }

        public override Task UpdateAsync(TodoItem todo)
        {
            faultSwitch.ThrowIfOn();
            return base.UpdateAsync(todo);
        }

        public override Task DeleteAsync(string userId, string id)
        {
            faultSwitch.ThrowIfOn();
            return base.DeleteAsync(userId, id);
        }
    }
}
