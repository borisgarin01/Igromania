using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Igromania.Web.Seo;

/// <summary>
/// Builds small schema.org JSON-LD documents for article, news and review pages.
/// System.Text.Json's default JavaScriptEncoder escapes &lt;, &gt; and &amp;, so the
/// resulting string is safe to place inside a script[type="application/ld+json"] tag.
/// </summary>
public static class JsonLdBuilder
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Encoder = JavaScriptEncoder.Default,
        WriteIndented = false
    };

    public static string ForArticle(
        string title,
        string description,
        string url,
        string imageUrl,
        string date,
        string author,
        string authorUrl,
        string section = null) =>
        Serialize(NewArticle("Article", title, description, url, imageUrl, date, author, authorUrl, section));

    public static string ForNews(
        string title,
        string description,
        string url,
        string imageUrl,
        string date,
        string author,
        string authorUrl,
        string section = null) =>
        Serialize(NewArticle("NewsArticle", title, description, url, imageUrl, date, author, authorUrl, section));

    public static string ForReview(
        string title,
        string description,
        string url,
        string imageUrl,
        string date,
        string author,
        string authorUrl,
        string gameTitle,
        string gameImageUrl,
        string rating,
        string verdict)
    {
        var data = NewArticle("Review", title, description, url, imageUrl, date, author, authorUrl, null);
        if (string.IsNullOrWhiteSpace(gameTitle) is false)
        {
            var game = new Dictionary<string, object>
            {
                ["@type"] = "VideoGame",
                ["name"] = gameTitle
            };
            if (string.IsNullOrWhiteSpace(gameImageUrl) is false)
            {
                game["image"] = gameImageUrl;
            }

            data["itemReviewed"] = game;
        }

        if (decimal.TryParse(rating, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal ratingValue))
        {
            data["reviewRating"] = new Dictionary<string, object>
            {
                ["@type"] = "Rating",
                ["ratingValue"] = ratingValue,
                ["bestRating"] = 10,
                ["worstRating"] = 0
            };
        }

        if (string.IsNullOrWhiteSpace(verdict) is false)
        {
            data["reviewBody"] = verdict;
        }

        return Serialize(data);
    }

    private static Dictionary<string, object> NewArticle(
        string schemaType,
        string title,
        string description,
        string url,
        string imageUrl,
        string date,
        string author,
        string authorUrl,
        string section)
    {
        var data = new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = schemaType,
            ["headline"] = title ?? string.Empty,
            ["url"] = url
        };
        if (string.IsNullOrWhiteSpace(description) is false)
        {
            data["description"] = description;
        }

        if (string.IsNullOrWhiteSpace(imageUrl) is false)
        {
            data["image"] = imageUrl;
        }

        string isoDate = ToIsoDate(date);
        if (isoDate is not null)
        {
            data["datePublished"] = isoDate;
        }

        if (string.IsNullOrWhiteSpace(author) is false)
        {
            var person = new Dictionary<string, object>
            {
                ["@type"] = "Person",
                ["name"] = author
            };
            if (string.IsNullOrWhiteSpace(authorUrl) is false
                && Uri.TryCreate(new Uri(url, UriKind.Absolute), authorUrl, out Uri authorUri))
            {
                person["url"] = authorUri.ToString();
            }

            data["author"] = person;
        }

        if (string.IsNullOrWhiteSpace(section) is false)
        {
            data["articleSection"] = section;
        }

        data["publisher"] = new Dictionary<string, object>
        {
            ["@type"] = "Organization",
            ["name"] = "Игромания"
        };
        return data;
    }

    private static string ToIsoDate(string value)
    {
        if (DateTime.TryParseExact(
                value,
                "dd MMMM yyyy",
                new CultureInfo("ru-RU"),
                DateTimeStyles.None,
                out DateTime date))
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        if (DateTime.TryParse(value, new CultureInfo("ru-RU"), DateTimeStyles.None, out date))
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        return null;
    }

    private static string Serialize(Dictionary<string, object> data) =>
        JsonSerializer.Serialize(data, Options);
}
