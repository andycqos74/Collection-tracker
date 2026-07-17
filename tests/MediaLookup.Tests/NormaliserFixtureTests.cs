using FluentAssertions;
using MediaLookup.Domain.Models;
using MediaLookup.Tests.TestSupport;
using MediaLookup.Tests.TestSupport.Samples;
using Xunit;

namespace MediaLookup.Tests;

/// <summary>
/// Proves the offline fixture harness (§8): a captured provider response is
/// deserialised and run through a normaliser, and the resulting MediaItem is
/// asserted field-by-field. No network, no keys.
/// </summary>
public sealed class NormaliserFixtureTests
{
    [Fact]
    public void GoogleBooks_volume_normalises_to_expected_media_item()
    {
        var raw = FixtureLoader.Load<GoogleBooksVolume>("google-books-volume.json");
        var normaliser = new SampleGoogleBooksNormaliser();

        var item = normaliser.Normalise(raw);

        item.Category.Should().Be(MediaCategory.Book);
        item.Title.Should().Be("The Pragmatic Programmer");
        item.Subtitle.Should().Be("Your Journey to Mastery");
        item.Publisher.Should().Be("Addison-Wesley Professional");
        item.Source.Should().Be("google-books");
        item.Creators.Should().BeEquivalentTo(new[]
        {
            new Creator("author", "Andrew Hunt"),
            new Creator("author", "David Thomas"),
        });
        item.Genres.Should().ContainSingle().Which.Should().Be("Computers");
        item.Identifiers.Isbn13.Should().Be("9780135957059");
        item.Identifiers.Isbn10.Should().Be("0135957052");
        item.CoverImageUrl.Should().NotBeNullOrWhiteSpace();
        item.Year.Should().Be(2019);
        item.ReleaseDate.Should().Be(new DateTimeOffset(2019, 9, 13, 0, 0, 0, TimeSpan.Zero));
        item.ExternalUrls.Should().ContainSingle().Which.Source.Should().Be("google-books");
    }

    [Fact]
    public void Fixture_loader_throws_a_clear_error_for_a_missing_file()
    {
        var act = () => FixtureLoader.ReadText("does-not-exist.json");
        act.Should().Throw<FileNotFoundException>();
    }
}
