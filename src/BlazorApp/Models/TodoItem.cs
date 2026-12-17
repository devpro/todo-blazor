using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Devpro.TodoList.BlazorApp.Models;

public class TodoItem
{
    public const int TitleMaxLength = 200;

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string UserId { get; init; } = null!;

    public string Title { get; set; } = string.Empty;

    [BsonElement("is_done")]
    public bool IsDone { get; set; }
}
