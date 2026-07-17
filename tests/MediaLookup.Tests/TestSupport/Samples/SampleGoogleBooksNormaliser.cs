using System.Globalization;
using MediaLookup.Domain.Abstractions;
using MediaLookup.Domain.Models;

namespace MediaLookup.Tests.TestSupport.Samples;

/// <summary>
/// A worked example of <see cref="IProviderNormaliser{TRaw}"/> mapping a Google
/// Books volume onto <see cref="MediaItem"/>. It shows the pattern Phase 1's
/// real normalisers follow and gives the fixture harness something to verify.
/// </summary>
public sealed class SampleGoogleBooksNormaliser : IProviderNormaliser<GoogleBooksVolume>
{
    public string Source => "google-books";

    public MediaItem Normalise(GoogleBooksVolume raw)
    {
        var info = raw.VolumeInfo ?? new GoogleBooksVolumeInfo();

        var item = new MediaItem
        {
            Category = MediaCategory.Book,
            Title = info.Title ?? string.Empty,
            SortTitle = (info.Title ?? string.Empty).ToLowerInvariant(),
            Subtitle = info.Subtitle,
            Publisher = info.Publisher,
            Description = info.Description,
            CoverImageUrl = info.ImageLinks?.Thumbnail,
            Source = Source,
            Confidence = 1.0,
        };

        if (info.Authors is { Count: > 0 })
        {
            foreach (var author in info.Authors)
            {
                item.Creators.Add(new Creator("author", author));
            }
        }

        if (info.Categories is { Count: > 0 })
        {
            foreach (var genre in info.Categories)
            {
                item.Genres.Add(genre);
            }
        }

        foreach (var industryId in info.IndustryIdentifiers ?? new())
        {
            switch (industryId.Type)
            {
                case "ISBN_13":
                    item.Identifiers.Isbn13 = industryId.Identifier;
                    break;
                case "ISBN_10":
                    item.Identifiers.Isbn10 = industryId.Identifier;
                    break;
            }
        }

        if (TryParseDate(info.PublishedDate, out var released))
        {
            item.ReleaseDate = released;
            item.Year = released.Year;
        }

        if (!string.IsNullOrWhiteSpace(info.InfoLink))
        {
            item.ExternalUrls.Add(new ExternalUrl(Source, info.InfoLink));
        }

        return item;
    }

    private static bool TryParseDate(string? value, out DateTimeOffset date)
    {
        date = default;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        // Google Books dates come as "yyyy", "yyyy-MM" or "yyyy-MM-dd".
        string[] formats = { "yyyy-MM-dd", "yyyy-MM", "yyyy" };
        if (DateTimeOffset.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out date))
        {
            return true;
        }

        return DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out date);
    }
}
