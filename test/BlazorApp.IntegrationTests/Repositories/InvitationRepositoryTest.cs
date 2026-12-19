using System;
using System.Threading.Tasks;
using AwesomeAssertions;
using Devpro.TodoList.BlazorApp.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Devpro.TodoList.BlazorApp.IntegrationTests.Repositories;

[Trait("Category", "IntegrationTests")]
public class InvitationRepositoryTest(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>, IAsyncLifetime
{
    // marks the invitations of this test class, so that the cleanup removes them and nothing else
    private readonly string _creator = $"test-{Guid.NewGuid():N}";

    private static DateTime InAWeek => DateTime.UtcNow.AddDays(7);

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync()
    {
        var database = factory.Services.GetRequiredService<IMongoDatabase>();
        await database.GetCollection<BsonDocument>("invitation").DeleteManyAsync(new BsonDocument("created_by", _creator));
        GC.SuppressFinalize(this);
    }

    private static string NewEmail() => $"{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task ClaimAsync_WhenUsedTwice_AcceptsOnlyTheFirst()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<InvitationRepository>();
        var token = await repository.CreateAsync(_creator, InAWeek);

        (await repository.ClaimAsync(token, NewEmail(), isEmailRequired: false)).Should().BeTrue();
        (await repository.ClaimAsync(token, NewEmail(), isEmailRequired: false)).Should().BeFalse();
        (await repository.FindValidAsync(token)).Should().BeNull();
    }

    [Fact]
    public async Task ClaimAsync_WhenExpired_Refuses()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<InvitationRepository>();
        var token = await repository.CreateAsync(_creator, DateTime.UtcNow.AddMinutes(-1));

        (await repository.FindValidAsync(token)).Should().BeNull();
        (await repository.ClaimAsync(token, NewEmail(), isEmailRequired: false)).Should().BeFalse();
    }

    [Fact]
    public async Task ClaimAsync_WhenTiedToAnEmail_AcceptsOnlyThatEmail()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<InvitationRepository>();
        var email = NewEmail();
        var token = await repository.CreateAsync(_creator, InAWeek, email.ToUpperInvariant());

        (await repository.ClaimAsync(token, NewEmail(), isEmailRequired: false)).Should().BeFalse();
        (await repository.ClaimAsync(token, email, isEmailRequired: true)).Should().BeTrue();
    }

    [Fact]
    public async Task ClaimAsync_WhenEmailIsRequiredAndInvitationIsOpen_Refuses()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<InvitationRepository>();
        var token = await repository.CreateAsync(_creator, InAWeek);

        (await repository.ClaimAsync(token, NewEmail(), isEmailRequired: true)).Should().BeFalse();
        (await repository.FindValidAsync(token)).Should().NotBeNull();
    }

    [Fact]
    public async Task ReleaseAsync_AfterClaim_MakesTheInvitationUsableAgain()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<InvitationRepository>();
        var token = await repository.CreateAsync(_creator, InAWeek);
        await repository.ClaimAsync(token, NewEmail(), isEmailRequired: false);

        await repository.ReleaseAsync(token);

        (await repository.FindValidAsync(token)).Should().NotBeNull();
    }

    [Fact]
    public async Task RevokeAsync_WhenPending_RemovesIt()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<InvitationRepository>();
        var token = await repository.CreateAsync(_creator, InAWeek);
        var invitation = await repository.FindValidAsync(token);

        (await repository.FindPendingAsync()).Should().Contain(i => i.Id == invitation!.Id);
        await repository.RevokeAsync(invitation!.Id);

        (await repository.FindValidAsync(token)).Should().BeNull();
        (await repository.FindPendingAsync()).Should().NotContain(i => i.Id == invitation.Id);
    }

    [Fact]
    public void HashToken_MatchesTheOperatorScript()
    {
        // matches printf '%s' abc | sha256sum, which scripts/create_invitation.sh uses
        InvitationRepository.HashToken("abc").Should().Be("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad");
    }
}
