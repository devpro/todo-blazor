using System.Security.Cryptography;
using System.Text;
using Devpro.TodoList.BlazorApp.Models;
using Microsoft.AspNetCore.WebUtilities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Devpro.TodoList.BlazorApp.Repositories;

public class InvitationRepository : RepositoryBase
{
    private readonly IMongoCollection<Invitation> _invitations;

    public InvitationRepository(IMongoDatabase mongoDatabase, ILogger<InvitationRepository> logger)
        : base(mongoDatabase, logger)
    {
        _invitations = GetCollection<Invitation>();
    }

    protected override string CollectionName => "invitation";

    /// <summary>
    /// Saves a new invitation and returns its token, which exists nowhere else.
    /// </summary>
    public virtual async Task<string> CreateAsync(string createdBy, DateTime expiresAt, string? email = null)
    {
        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        await _invitations.InsertOneAsync(new Invitation
        {
            Id = ObjectId.GenerateNewId().ToString(),
            TokenHash = HashToken(token),
            Email = email?.Trim().ToLowerInvariant(),
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt.ToUniversalTime()
        });
        return token;
    }

    public virtual async Task<List<Invitation>> FindPendingAsync()
    {
        var now = DateTime.UtcNow;
        return await _invitations.Find(i => i.UsedAt == null && i.ExpiresAt > now)
            .SortBy(i => i.ExpiresAt)
            .ToListAsync();
    }

    public virtual async Task<Invitation?> FindValidAsync(string token)
    {
        var hash = HashToken(token);
        var now = DateTime.UtcNow;
        return await _invitations.Find(i => i.TokenHash == hash && i.UsedAt == null && i.ExpiresAt > now).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Marks the invitation as used by the email, in one operation, so that two registrations cannot share it.
    /// With <paramref name="isEmailRequired"/>, an invitation open to any address is refused.
    /// </summary>
    public virtual async Task<bool> ClaimAsync(string token, string email, bool isEmailRequired)
    {
        var hash = HashToken(token);
        var address = email.Trim().ToLowerInvariant();
        var now = DateTime.UtcNow;
        var filter = Builders<Invitation>.Filter.Where(i => i.TokenHash == hash && i.UsedAt == null && i.ExpiresAt > now)
            & (isEmailRequired
                ? Builders<Invitation>.Filter.Where(i => i.Email == address)
                : Builders<Invitation>.Filter.Where(i => i.Email == null || i.Email == address));
        var update = Builders<Invitation>.Update.Set(i => i.UsedAt, now).Set(i => i.UsedBy, address);

        var result = await _invitations.UpdateOneAsync(filter, update);
        return result.ModifiedCount == 1;
    }

    /// <summary>
    /// Makes a claimed invitation usable again, when the account could not be created.
    /// </summary>
    public virtual async Task ReleaseAsync(string token)
    {
        var hash = HashToken(token);
        var update = Builders<Invitation>.Update.Unset(i => i.UsedAt).Unset(i => i.UsedBy);
        await _invitations.UpdateOneAsync(i => i.TokenHash == hash, update);
    }

    // keeps a used invitation, because it records who let the account in
    public virtual async Task RevokeAsync(string id)
    {
        await _invitations.DeleteOneAsync(i => i.Id == id && i.UsedAt == null);
    }

    internal static string HashToken(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
