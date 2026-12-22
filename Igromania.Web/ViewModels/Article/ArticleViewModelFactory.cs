using System;
using System.Collections.Generic;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Home;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace Igromania.Web.ViewModels.Article;

public sealed class ArticleViewModelFactory
{
    private readonly HomeViewModelFactory _homeViewModelFactory;
    private readonly IPublishedContentQuery _contentQuery;
    private readonly IPublishedValueFallback _publishedValueFallback;

    public ArticleViewModelFactory(
        HomeViewModelFactory homeViewModelFactory,
        IPublishedContentQuery contentQuery,
        IPublishedValueFallback publishedValueFallback)
    {
        _homeViewModelFactory = homeViewModelFactory;
        _contentQuery = contentQuery;
        _publishedValueFallback = publishedValueFallback;
    }

    public ArticleViewModel Create(IPublishedContent content)
    {
        IPublishedContent home = _contentQuery.ContentAtRoot()
            .FirstOrDefault(item => item.ContentType.Alias == HomeContentAliases.HomePageContentType);
        HomeViewModel site = home is null
            ? _homeViewModelFactory.CreateFromSnapshot()
            : _homeViewModelFactory.Create(home);

        string title = Text(content, ArticleContentAliases.Title, content.Name);
        string description = Text(content, ArticleContentAliases.Description, string.Empty);
        string coverImage = Text(content, ArticleContentAliases.CoverImageUrl, string.Empty);
        string path = ArticleUrlHelper.GetPath(content);

        HeadViewModel head = site.Head;
        head.Title = $"{title} — Игромания";
        head.Description = description;
        head.OgTitle = title;
        head.OgDescription = description;
        head.OgImage = coverImage;
        head.OgUrl = path;
        head.CanonicalUrl = path;
        head.OgType = "article";

        return new ArticleViewModel
        {
            ContentId = content.Id,
            Head = head,
            Header = site.Header,
            Sidebar = site.Sidebar,
            Footer = site.Footer,
            MobileNavigation = site.MobileNavigation,
            Title = title,
            MaterialId = Text(content, ArticleContentAliases.MaterialId, string.Empty),
            ArticleSlug = Text(content, ArticleContentAliases.ArticleSlug, string.Empty),
            ArticleDate = Text(content, ArticleContentAliases.ArticleDate, string.Empty),
            Category = Text(content, ArticleContentAliases.Category, string.Empty),
            CategoryUrl = Text(content, ArticleContentAliases.CategoryUrl, string.Empty),
            Author = Text(content, ArticleContentAliases.Author, string.Empty),
            AuthorUrl = Text(content, ArticleContentAliases.AuthorUrl, string.Empty),
            Tags = Strings(Value<IEnumerable<string>>(content, ArticleContentAliases.Tags)),
            Description = description,
            CoverImageUrl = coverImage,
            CoverImageAlt = Text(content, ArticleContentAliases.CoverImageAlt, string.Empty),
            CoverCaption = Text(content, ArticleContentAliases.CoverCaption, string.Empty),
            BodyHtml = Html(content, ArticleContentAliases.Body, string.Empty),
            Related = ParseRelated(Text(content, ArticleContentAliases.RelatedLinks, string.Empty)),
            RelatedAllUrl = Text(content, ArticleContentAliases.RelatedAllUrl, string.Empty),
            Url = path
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

    private static List<ArticleRelatedLinkViewModel> ParseRelated(string value)
    {
        var result = new List<ArticleRelatedLinkViewModel>();
        foreach (string line in (value ?? string.Empty)
                     .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                     .Select(item => item.Trim())
                     .Where(item => item.Length > 0))
        {
            string[] parts = line.Split('|', 2, StringSplitOptions.TrimEntries);
            if (parts.Length == 2 && parts[0].Length > 0 && parts[1].Length > 0)
            {
                result.Add(new ArticleRelatedLinkViewModel { Title = parts[0], Url = parts[1] });
            }
        }

        return result;
    }
}
