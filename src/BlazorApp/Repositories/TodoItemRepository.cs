using Devpro.TodoList.BlazorApp.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Devpro.TodoList.BlazorApp.Repositories;

public class TodoItemRepository : RepositoryBase
{
    private readonly IMongoCollection<TodoItem> _todoItems;

    public TodoItemRepository(IMongoDatabase mongoDatabase, ILogger<TodoItemRepository> logger)
        : base(mongoDatabase, logger)
    {
        _todoItems = GetCollection<TodoItem>();
    }

    protected override string CollectionName => "todo_item";

    public virtual async Task<List<TodoItem>> FindAsync(string userId)
    {
        // sorts on the identifier, because it starts with the creation time
        return await _todoItems.Find(t => t.UserId == userId)
            .SortByDescending(t => t.Id)
            .ToListAsync();
    }

    public virtual async Task<TodoItem> FindByIdAsync(string userId, string id)
    {
        return await _todoItems.Find(t => t.UserId == userId && t.Id == id).FirstOrDefaultAsync();
    }

    public virtual async Task CreateAsync(TodoItem todo)
    {
        if (string.IsNullOrEmpty(todo.Id))
        {
            todo.Id = ObjectId.GenerateNewId().ToString();
        }

        // replaces instead of inserting, so that a retry succeeds when the first save worked but its answer was lost
        await _todoItems.ReplaceOneAsync(t => t.Id == todo.Id, todo, new ReplaceOptions { IsUpsert = true });
    }

    public virtual async Task UpdateAsync(TodoItem todo)
    {
        await _todoItems.ReplaceOneAsync(t => t.Id == todo.Id, todo);
    }

    public virtual async Task DeleteAsync(string id)
    {
        await _todoItems.DeleteOneAsync(t => t.Id == id);
    }
}
