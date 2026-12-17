using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Devpro.TodoList.BlazorApp.Models;

public class Invitation
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    // keeps only the hash, so that a copy of the database gives no usable link
    [BsonElement("token_hash")]
    public string TokenHash { get; set; } = string.Empty;

    // limits the invitation to one address when set, in lower case
    public string? Email { get; set; }

    [BsonElement("created_by")]
    public string CreatedBy { get; set; } = string.Empty;

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; }

    [BsonElement("expires_at")]
    public DateTime ExpiresAt { get; set; }

    [BsonElement("used_at")]
    public DateTime? UsedAt { get; set; }

    [BsonElement("used_by")]
    public string? UsedBy { get; set; }
}
