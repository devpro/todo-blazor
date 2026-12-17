using System.Collections.Generic;
using AwesomeAssertions;
using Devpro.TodoList.BlazorApp.Configuration;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Devpro.TodoList.BlazorApp.UnitTests.Configuration;

public class AdminSettingsUnitTest
{
    [Theory]
    [InlineData("admin@example.com", true)]
    [InlineData(" Admin@Example.COM ", true)]
    [InlineData("other@example.com", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsAdmin_WithConfiguredEmails_MatchesIgnoringCase(string? email, bool isExpected)
    {
        var settings = new AdminSettings(BuildConfiguration(new Dictionary<string, string?>
        {
            ["Admin:Emails:0"] = "ops@example.com",
            ["Admin:Emails:1"] = "admin@example.com"
        }));

        settings.IsAdmin(email).Should().Be(isExpected);
    }

    [Fact]
    public void IsAdmin_WithoutSetting_IsFalse()
    {
        var settings = new AdminSettings(BuildConfiguration([]));

        settings.IsAdmin("admin@example.com").Should().BeFalse();
    }

    private static IConfiguration BuildConfiguration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();
}
