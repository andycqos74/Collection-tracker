using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using MediaLookup.Domain.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MediaLookup.Tests;

/// <summary>
/// End-to-end tests over the §7 endpoints using the real DI graph and the
/// Phase 0 stub service. No live provider keys are required.
/// </summary>
public sealed class ApiEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    private readonly WebApplicationFactory<Program> _factory;

    public ApiEndpointTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task Search_returns_stub_items()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/search?q=dune&category=book");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<MediaItem>>(Json);
        items.Should().NotBeNull();
        items!.Should().ContainSingle();
        items[0].Category.Should().Be(MediaCategory.Book);
        items[0].Source.Should().Be("stub");
    }

    [Fact]
    public async Task Search_serialises_category_as_lowercase_token()
    {
        var client = _factory.CreateClient();

        var raw = await client.GetStringAsync("/api/search?q=dune&category=book");

        raw.Should().Contain("\"category\":\"book\"", "the §7 contract uses lowercase category tokens");
    }

    [Fact]
    public async Task Search_without_query_is_a_bad_request()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/search?q=");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Search_with_unknown_category_is_a_bad_request()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/search?q=dune&category=vinyl");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Search_without_category_fans_out_across_all_categories()
    {
        var client = _factory.CreateClient();

        var items = await client.GetFromJsonAsync<List<MediaItem>>("/api/search?q=matrix", Json);

        items.Should().NotBeNull();
        items!.Select(i => i.Category).Distinct().Should().HaveCount(Enum.GetValues<MediaCategory>().Length);
    }

    [Fact]
    public async Task Isbn_barcode_returns_a_high_confidence_book()
    {
        var client = _factory.CreateClient();

        var items = await client.GetFromJsonAsync<List<MediaItem>>("/api/lookup/barcode?code=9780441013593", Json);

        items.Should().NotBeNull();
        items!.Should().ContainSingle();
        items[0].Category.Should().Be(MediaCategory.Book);
        items[0].Identifiers.Isbn13.Should().Be("9780441013593");
        items[0].Confidence.Should().BeGreaterThan(0.9);
    }

    [Fact]
    public async Task Non_numeric_barcode_is_a_bad_request()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/lookup/barcode?code=not-digits");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Image_lookup_returns_a_ranked_item()
    {
        var client = _factory.CreateClient();

        using var content = new MultipartFormDataContent();
        var imagePart = new ByteArrayContent(new byte[] { 1, 2, 3, 4 });
        imagePart.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
        content.Add(imagePart, "image", "cover.jpg");
        content.Add(new StringContent("comic"), "category");

        var response = await client.PostAsync("/api/lookup/image", content);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<MediaItem>>(Json);
        items.Should().NotBeNull();
        items!.Should().ContainSingle();
        items[0].Category.Should().Be(MediaCategory.Comic);
    }

    [Fact]
    public async Task Image_lookup_without_a_file_is_a_bad_request()
    {
        var client = _factory.CreateClient();
        using var content = new MultipartFormDataContent();
        var response = await client.PostAsync("/api/lookup/image", content);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Item_can_be_retrieved_from_cache_after_a_search()
    {
        var client = _factory.CreateClient();

        var items = await client.GetFromJsonAsync<List<MediaItem>>("/api/search?q=dune&category=book", Json);
        var id = items!.Single().InternalId;

        var fetched = await client.GetFromJsonAsync<MediaItem>($"/api/item/{id}", Json);

        fetched.Should().NotBeNull();
        fetched!.InternalId.Should().Be(id);
    }

    [Fact]
    public async Task Unknown_item_id_returns_not_found()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync($"/api/item/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Health_endpoint_is_ok()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/health");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
