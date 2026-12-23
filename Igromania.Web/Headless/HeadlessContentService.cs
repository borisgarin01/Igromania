using System;
using System.Collections.Generic;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Headless;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace Igromania.Web.Headless;

public sealed class HeadlessContentService
{
    public const string NewsAlias = "new";
    public const string ReviewAlias = "review";
    public const string ArticleAlias = "article";

    /// <summary>
    /// Prefix for cached per-alias content lists. The invalidation handler removes all keys with this prefix.
    /// </summary>
    public const string CacheKeyPrefix = "headless-content-";

    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(1);

    private readonly IPublishedContentQuery _contentQuery;
    private readonly AppCaches _appCaches;

    public HeadlessContentService(IPublishedContentQuery contentQuery, AppCaches appCaches)
    {
        _contentQuery = contentQuery;
        _appCaches = appCaches;
    }

    public static string GetAliasForResource(string resource) => resource?.ToLowerInvariant() switch
    {
        "news" => NewsAlias,
        "reviews" => ReviewAlias,
        "articles" => ArticleAlias,
        _ => null
    };

    public static string GetResourceForAlias(string alias) => alias switch
    {
        NewsAlias => "news",
        ReviewAlias => "reviews",
        ArticleAlias => "articles",
        _ => alias
    };

    public IReadOnlyList<IPublishedContent> All(string alias) =>
        _appCaches.RuntimeCache.GetCacheItem<IReadOnlyList<IPublishedContent>>(
            CacheKeyPrefix + alias,
            () => _contentQuery.ContentAtRoot()
                .SelectMany(root => root.DescendantsOrSelf())
                .Where(content => content.ContentType.Alias == alias)
                .ToList(),
            CacheDuration);

    public HeadlessContentSummary ToSummary(IPublishedContent content) =>
        Fill(new HeadlessContentSummary(), content);

    public HeadlessContentDetail ToDetail(IPublishedContent content)
    {
        HeadlessContentDetail detail = Fill(new HeadlessContentDetail(), content);
        detail.BodyHtml = content.Value<IHtmlEncodedString>("body")?.ToHtmlString()
            ?? content.Value<string>("body")
            ?? string.Empty;
        detail.Related = ParseRelated(content.Value<string>("relatedLinks"));
        detail.RelatedAllUrl = content.Value<string>("relatedAllUrl") ?? string.Empty;

        if (content.ContentType.Alias == ReviewAlias)
        {
            detail.Rating = content.Value<string>("rating") ?? string.Empty;
            detail.RatingColor = content.Value<string>("ratingColor") ?? string.Empty;
            detail.UserRating = content.Value<string>("userRating") ?? string.Empty;
            detail.UserRatingColor = content.Value<string>("userRatingColor") ?? string.Empty;
            detail.GameTitle = content.Value<string>("gameTitle") ?? string.Empty;
            detail.GameCoverUrl = content.Value<string>("gameCoverUrl") ?? string.Empty;
            detail.GameCoverAlt = content.Value<string>("gameCoverAlt") ?? string.Empty;
            detail.Verdict = content.Value<string>("verdict") ?? string.Empty;
            detail.Pros = SplitLines(content.Value<string>("pros"));
            detail.Cons = SplitLines(content.Value<string>("cons"));
            detail.HowWePlayed = SplitLines(content.Value<string>("howWePlayed"));
            detail.Localization = content.Value<string>("localization") ?? string.Empty;
        }

        return detail;
    }

    public static DateTime GetSortDate(IPublishedContent content)
    {
        string value = content.ContentType.Alias switch
        {
            NewsAlias => content.Value<string>("newsDate"),
            ReviewAlias => content.Value<string>("reviewDate"),
            ArticleAlias => content.Value<string>("articleDate"),
            _ => null
        };
        if (string.Equals(value, "Вчера", StringComparison.OrdinalIgnoreCase))
        {
            return DateTime.Today.AddDays(-1);
        }

        if (DateTime.TryParseExact(
                value,
                "dd MMMM yyyy",
                new System.Globalization.CultureInfo("ru-RU"),
                System.Globalization.DateTimeStyles.None,
                out DateTime date))
        {
            return date;
        }

        return content.UpdateDate;
    }

    private static T Fill<T>(T dto, IPublishedContent content)
        where T : HeadlessContentSummary
    {
        string alias = content.ContentType.Alias;
        string authorUrl = content.Value<string>("authorUrl") ?? string.Empty;
        dto.Id = content.Id;
        dto.Key = content.Key;
        dto.ContentType = GetResourceForAlias(alias);
        dto.MaterialId = content.Value<string>("materialId") ?? content.Id.ToString();
        dto.Slug = alias switch
        {
            NewsAlias => content.Value<string>("newsSlug"),
            ReviewAlias => content.Value<string>("reviewSlug"),
            ArticleAlias => content.Value<string>("articleSlug"),
            _ => null
        } ?? string.Empty;
        dto.Title = content.Value<string>("title") ?? content.Name;
        dto.Description = content.Value<string>("description") ?? string.Empty;
        dto.Url = ContentUrlHelper.GetPath(content);
        dto.CoverImageUrl = content.Value<string>("coverImageUrl") ?? string.Empty;
        dto.CoverImageAlt = content.Value<string>("coverImageAlt") ?? string.Empty;
        dto.CoverCaption = content.Value<string>("coverCaption") ?? string.Empty;
        dto.Category = content.Value<string>("category") ?? string.Empty;
        dto.CategoryUrl = content.Value<string>("categoryUrl") ?? string.Empty;
        dto.Date = alias switch
        {
            NewsAlias => content.Value<string>("newsDate"),
            ReviewAlias => content.Value<string>("reviewDate"),
            ArticleAlias => content.Value<string>("articleDate"),
            _ => null
        } ?? string.Empty;
        dto.Author = content.Value<string>("author") ?? string.Empty;
        dto.AuthorUrl = authorUrl;
        dto.AuthorId = ParseAuthorId(authorUrl);
        dto.Tags = (content.Value<IEnumerable<string>>("tags") ?? Enumerable.Empty<string>())
            .Where(tag => string.IsNullOrWhiteSpace(tag) is false)
            .Select(tag => tag.Trim())
            .ToList();
        dto.UpdatedAt = content.UpdateDate;
        return dto;
    }

    private static int? ParseAuthorId(string authorUrl)
    {
        const string prefix = "/authors/";
        if (authorUrl.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) is false)
        {
            return null;
        }

        string value = authorUrl[prefix.Length..].Trim('/');
        return int.TryParse(value, out int id) ? id : null;
    }

    private static IReadOnlyList<HeadlessLink> ParseRelated(string value)
    {
        var result = new List<HeadlessLink>();
        foreach (string line in (value ?? string.Empty)
                     .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                     .Select(item => item.Trim())
                     .Where(item => item.Length > 0))
        {
            string[] parts = line.Split('|', 2, StringSplitOptions.TrimEntries);
            if (parts.Length == 2 && parts[0].Length > 0 && parts[1].Length > 0)
            {
                result.Add(new HeadlessLink { Title = parts[0], Url = parts[1] });
            }
        }

        return result;
    }

    private static IReadOnlyList<string> SplitLines(string value) =>
        (value ?? string.Empty)
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(item => item.Trim().TrimEnd(';').Trim())
            .Where(item => item.Length > 0)
            .ToList();
}
