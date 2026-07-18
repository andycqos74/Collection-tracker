using FluentAssertions;
using MediaLookup.Domain.Models;
using MediaLookup.Infrastructure.Caching;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace MediaLookup.Tests;

public sealed class CacheTests
{
    private static InMemoryMediaCache NewCache() =>
        new(new MemoryCache(new MemoryCacheOptions()));

    [Fact]
    public void Set_then_get_by_id_round_trips()
    {
        var cache = NewCache();
        var item = new MediaItem { Title = "Dune", Category = MediaCategory.Book };

        cache.Set(item);

        cache.TryGetById(item.InternalId, out var found).Should().BeTrue();
        found!.Title.Should().Be("Dune");
    }

    [Fact]
    public void Set_indexes_by_populated_identifiers()
    {
        var cache = NewCache();
        var item = new MediaItem { Title = "Dune", Category = MediaCategory.Book };
        item.Identifiers.Isbn13 = "9780441013593";

        cache.Set(item);

        cache.TryGetByIdentifier("isbn13:9780441013593", out var found).Should().BeTrue();
        found!.Title.Should().Be("Dune");
    }

    [Fact]
    public void Missing_id_returns_false()
    {
        var cache = NewCache();
        cache.TryGetById(Guid.NewGuid(), out var found).Should().BeFalse();
        found.Should().BeNull();
    }

    [Fact]
    public void SetQuery_stores_the_result_set_and_each_item()
    {
        var cache = NewCache();
        var items = new List<MediaItem>
        {
            new() { Title = "A", Category = MediaCategory.Film },
            new() { Title = "B", Category = MediaCategory.Film },
        };

        cache.SetQuery("query:film:matrix", items);

        cache.TryGetQuery("query:film:matrix", out var found).Should().BeTrue();
        found!.Should().HaveCount(2);
        cache.TryGetById(items[0].InternalId, out _).Should().BeTrue();
    }
}
