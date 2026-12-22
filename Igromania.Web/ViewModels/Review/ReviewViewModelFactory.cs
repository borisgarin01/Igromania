using System;
using System.Collections.Generic;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Home;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace Igromania.Web.ViewModels.Review;

public sealed class ReviewViewModelFactory
{
    private readonly HomeViewModelFactory _homeViewModelFactory;
    private readonly IPublishedContentQuery _contentQuery;
    private readonly IPublishedValueFallback _publishedValueFallback;

    public ReviewViewModelFactory(
        HomeViewModelFactory homeViewModelFactory,
        IPublishedContentQuery contentQuery,
        IPublishedValueFallback publishedValueFallback)
    {
        _homeViewModelFactory = homeViewModelFactory;
        _contentQuery = contentQuery;
        _publishedValueFallback = publishedValueFallback;
    }

    public ReviewViewModel Create(IPublishedContent content)
    {
        IPublishedContent home = _contentQuery.ContentAtRoot()
            .FirstOrDefault(item => item.ContentType.Alias == HomeContentAliases.HomePageContentType);
        HomeViewModel site = home is null
            ? _homeViewModelFactory.CreateFromSnapshot()
            : _homeViewModelFactory.Create(home);

        string title = Text(content, ReviewContentAliases.Title, content.Name);
        string verdict = Text(content, ReviewContentAliases.Verdict, string.Empty);
        string coverImage = Text(content, ReviewContentAliases.CoverImageUrl, string.Empty);

        HeadViewModel head = site.Head;
        head.Title = $"{title} — Игромания";
        head.Description = verdict;
        head.OgTitle = title;
        head.OgDescription = verdict;
        head.OgImage = coverImage;
        head.OgUrl = ReviewUrlHelper.GetPath(content);
        head.CanonicalUrl = ReviewUrlHelper.GetPath(content);
        head.OgType = "article";

        return new ReviewViewModel
        {
            ContentId = content.Id,
            Head = head,
            Header = site.Header,
            Sidebar = site.Sidebar,
            Footer = site.Footer,
            MobileNavigation = site.MobileNavigation,
            Title = title,
            MaterialId = Text(content, ReviewContentAliases.MaterialId, string.Empty),
            ReviewSlug = Text(content, ReviewContentAliases.ReviewSlug, string.Empty),
            ReviewDate = Text(content, ReviewContentAliases.ReviewDate, string.Empty),
            Author = Text(content, ReviewContentAliases.Author, string.Empty),
            AuthorUrl = Text(content, ReviewContentAliases.AuthorUrl, string.Empty),
            Tags = Strings(Value<IEnumerable<string>>(content, ReviewContentAliases.Tags)),
            GameTitle = Text(content, ReviewContentAliases.GameTitle, string.Empty),
            GameCoverUrl = Text(content, ReviewContentAliases.GameCoverUrl, string.Empty),
            GameCoverAlt = Text(content, ReviewContentAliases.GameCoverAlt, string.Empty),
            CoverImageUrl = coverImage,
            CoverImageAlt = Text(content, ReviewContentAliases.CoverImageAlt, string.Empty),
            CoverCaption = Text(content, ReviewContentAliases.CoverCaption, string.Empty),
            Rating = Text(content, ReviewContentAliases.Rating, string.Empty),
            RatingColor = Text(content, ReviewContentAliases.RatingColor, "#19b455"),
            UserRating = Text(content, ReviewContentAliases.UserRating, "-"),
            UserRatingColor = Text(content, ReviewContentAliases.UserRatingColor, "#7E7E80"),
            BodyHtml = Html(content, ReviewContentAliases.Body, string.Empty),
            Verdict = verdict,
            Pros = Lines(Text(content, ReviewContentAliases.Pros, string.Empty)),
            Cons = Lines(Text(content, ReviewContentAliases.Cons, string.Empty)),
            HowWePlayed = Lines(Text(content, ReviewContentAliases.HowWePlayed, string.Empty)),
            Localization = Text(content, ReviewContentAliases.Localization, string.Empty),
            Related = ParseRelated(Text(content, ReviewContentAliases.RelatedLinks, string.Empty)),
            RelatedAllUrl = Text(content, ReviewContentAliases.RelatedAllUrl, string.Empty),
            Url = ReviewUrlHelper.GetPath(content)
        };
    }

    private string Text(IPublishedElement content, string alias, string fallback) =>
        HasValue(content, alias)
            ? content.Value<string>(_publishedValueFallback, alias) ?? fallback
            : fallback;

    private T Value<T>(IPublishedElement content, string alias) =>
        HasValue(content, alias) ? content.Value<T>(_publishedValueFallback, alias) : default;

    private string Html(IPublishedElement content, string alias, string fallback)
    {
        if (HasValue(content, alias) is false)
        {
            return fallback;
        }

        return content.Value<IHtmlEncodedString>(_publishedValueFallback, alias)?.ToHtmlString()
            ?? content.Value<string>(_publishedValueFallback, alias)
            ?? fallback;
    }

    private static bool HasValue(IPublishedElement content, string alias) =>
        content.GetProperty(alias)?.HasValue() == true;

    private static List<string> Strings(IEnumerable<string> values) =>
        values?.Where(value => string.IsNullOrWhiteSpace(value) is false).Select(value => value.Trim()).ToList()
        ?? new List<string>();

    private static List<string> Lines(string value) =>
        (value ?? string.Empty)
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();

    private static List<ReviewRelatedLinkViewModel> ParseRelated(string value)
    {
        var result = new List<ReviewRelatedLinkViewModel>();
        foreach (string line in Lines(value))
        {
            string[] parts = line.Split('|', 2, StringSplitOptions.TrimEntries);
            if (parts.Length == 2 && parts[0].Length > 0 && parts[1].Length > 0)
            {
                result.Add(new ReviewRelatedLinkViewModel { Title = parts[0], Url = parts[1] });
            }
        }

        return result;
    }
}
