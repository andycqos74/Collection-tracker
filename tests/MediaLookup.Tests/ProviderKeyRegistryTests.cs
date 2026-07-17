using FluentAssertions;
using MediaLookup.Infrastructure.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace MediaLookup.Tests;

public sealed class ProviderKeyRegistryTests
{
    private static ProviderKeyRegistry NewRegistry(ProviderKeyOptions options) =>
        new(Options.Create(options), NullLogger<ProviderKeyRegistry>.Instance);

    [Fact]
    public void Configured_provider_is_reported_and_retrievable()
    {
        var options = new ProviderKeyOptions
        {
            Tmdb = new ProviderCredential { ApiKey = "secret" }
        };
        var registry = NewRegistry(options);

        registry.IsConfigured("tmdb").Should().BeTrue();
        registry.Get("tmdb")!.ApiKey.Should().Be("secret");
        registry.ConfiguredProviders.Should().Contain("tmdb");
    }

    [Fact]
    public void Oauth_provider_requires_both_client_id_and_secret()
    {
        var options = new ProviderKeyOptions
        {
            Igdb = new ProviderCredential { ClientId = "id" } // secret missing
        };
        var registry = NewRegistry(options);

        registry.IsConfigured("igdb").Should().BeFalse();
    }

    [Fact]
    public void Require_throws_for_an_unconfigured_provider()
    {
        var registry = NewRegistry(new ProviderKeyOptions());

        var act = () => registry.Require("tmdb");

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Unknown_provider_name_returns_null()
    {
        var registry = NewRegistry(new ProviderKeyOptions());
        registry.Get("nope").Should().BeNull();
    }
}
