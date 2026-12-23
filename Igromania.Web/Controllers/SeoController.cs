using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Igromania.Web.Cms;
using Igromania.Web.Games;
using Igromania.Web.Headless;
using Igromania.Web.Info;
using Igromania.Web.ViewModels.Info;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

public sealed class SeoController : Controller
{
    private static readonly XNamespace SitemapNs = "http://www.sitemaps.org/schemas/sitemap/0.9";

    private static readonly string[] SitemapSections =
    {
        "pages", "news", "articles", "reviews", "games", "tags", "rubrics", "plots"
    };

    private readonly IPublishedContentQuery _contentQuery;
    private readonly GameCatalog _gameCatalog;
    private readonly InfoPageCatalog _infoPageCatalog;

    public SeoController(
        IPublishedContentQuery contentQuery,
        GameCatalog gameCatalog,
        InfoPageCatalog infoPageCatalog)
    {
        _contentQuery = contentQuery;
        _gameCatalog = gameCatalog;
        _infoPageCatalog = infoPageCatalog;
    }

    [HttpGet("robots.txt")]
    [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
    public IActionResult Robots()
    {
        string body = string.Join("\n", new[]
        {
            "User-agent: *",
            "Allow: /",
            "Disallow: /api/",
            "Disallow: /admin/",
            "Disallow: /account/",
            "Disallow: /search/",
            string.Empty,
            "Sitemap: " + Absolute("/sitemap.xml"),
            string.Empty
        });
        return Content(body, "text/plain", Encoding.UTF8);
    }

    [HttpGet("sitemap.xml")]
    [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any)]
    public IActionResult SitemapIndex()
    {
        XElement root = new(SitemapNs + "sitemapindex",
            SitemapSections.Select(section => new XElement(
                SitemapNs + "sitemap",
                new XElement(SitemapNs + "loc", Absolute($"/sitemap-{section}.xml")))));
        return Xml(new XDocument(new XDeclaration("1.0", "utf-8", null), root));
    }

    [HttpGet("sitemap-{section}.xml")]
    [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any)]
    public IActionResult SitemapSection(string section)
    {
        if (SitemapSections.Contains(section, StringComparer.OrdinalIgnoreCase) is false)
        {
            return NotFound();
        }

        List<SitemapEntry> entries = section.ToLowerInvariant() switch
        {
            "pages" => StaticPageEntries(),
            "news" => ContentEntries("new"),
            "articles" => ContentEntries("article"),
            "reviews" => ContentEntries("review"),
            "games" => _gameCatalog.All
                .Select(game => new SitemapEntry($"/game/{game.Id}/{game.Slug}/", null))
                .ToList(),
            "tags" => TagEntries(),
            "rubrics" => ContentListingController.RubricSlugs
                .Select(slug => new SitemapEntry($"/{slug}/", null))
                .ToList(),
            "plots" => _infoPageCatalog.Plots
                .Select(plot => new SitemapEntry($"/plots/{plot.Slug}/", null))
                .ToList(),
            _ => new List<SitemapEntry>()
        };

        IEnumerable<XElement> urls = entries
            .Where(entry => string.IsNullOrWhiteSpace(entry.Path) is false)
            .GroupBy(entry => entry.Path, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(entry => entry.Path, StringComparer.Ordinal)
            .Select(entry =>
            {
                XElement url = new(
                    SitemapNs + "url",
                    new XElement(SitemapNs + "loc", Absolute(entry.Path)));
                if (entry.LastModified.HasValue)
                {
                    url.Add(new XElement(
                        SitemapNs + "lastmod",
                        entry.LastModified.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)));
                }

                return url;
            });

        XElement urlSet = new(SitemapNs + "urlset", urls);
        return Xml(new XDocument(new XDeclaration("1.0", "utf-8", null), urlSet));
    }

    [HttpGet("rss/yandex.rss")]
    [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any)]
    public IActionResult YandexRss()
    {
        List<IPublishedContent> materials = AllMaterials()
            .Where(content => TryGetMaterialPath(content) is not null)
            .OrderByDescending(HeadlessContentService.GetSortDate)
            .ThenByDescending(content => content.Id)
            .Take(50)
            .ToList();

        XElement channel = new(
            "channel",
            new XElement("title", "Игромания"),
            new XElement("link", Absolute("/")),
            new XElement("description", "Новости, обзоры и статьи о видеоиграх"),
            new XElement("language", "ru"),
            materials.Select(content =>
            {
                string url = Absolute(TryGetMaterialPath(content));
                DateTime publicationDate = HeadlessContentService.GetSortDate(content);
                return new XElement(
                    "item",
                    new XElement("title", content.Name),
                    new XElement("link", url),
                    new XElement("guid", new XAttribute("isPermaLink", "true"), url),
                    new XElement("pubDate", publicationDate.ToString("R", CultureInfo.InvariantCulture)),
                    new XElement("description", content.Value<string>("description") ?? string.Empty));
            }));

        XDocument document = new(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("rss", new XAttribute("version", "2.0"), channel));
        return Xml(document);
    }

    private List<SitemapEntry> StaticPageEntries()
    {
        var entries = new List<SitemapEntry>
        {
            new("/", null),
            new("/news/", null),
            new("/articles/", null),
            new("/reviews/", null),
            new("/games/", null)
        };
        entries.AddRange(_infoPageCatalog.Pages.Select(page => new SitemapEntry(NormalizePath(page.Path), null)));
        return entries;
    }

    private List<SitemapEntry> ContentEntries(string contentTypeAlias) =>
        AllMaterials()
            .Where(content => content.ContentType.Alias == contentTypeAlias)
            .Select(content => new { Content = content, Path = TryGetMaterialPath(content) })
            .Where(item => item.Path is not null)
            .Select(item => new SitemapEntry(
                item.Path,
                item.Content.UpdateDate.ToUniversalTime()))
            .ToList();

    private List<SitemapEntry> TagEntries()
    {
        return AllMaterials()
            .SelectMany(content => content.Value<IEnumerable<string>>("tags") ?? Enumerable.Empty<string>())
            .Where(tag => string.IsNullOrWhiteSpace(tag) is false)
            .Select(tag => tag.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(tag => tag, StringComparer.Create(new CultureInfo("ru-RU"), true))
            .Select(tag => new SitemapEntry($"/tags/{Uri.EscapeDataString(tag)}/", null))
            .ToList();
    }

    private IEnumerable<IPublishedContent> AllMaterials() =>
        _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .Where(content => content.ContentType.Alias is "new" or "article" or "review");

    private static string NormalizePath(string path)
    {
        string value = "/" + (path ?? string.Empty).Trim().Trim('/');
        return value == "/" ? "/" : value + "/";
    }

    private static string TryGetMaterialPath(IPublishedContent content)
    {
        (string materialId, string slug, string prefix) = content.ContentType.Alias switch
        {
            "new" => (NewsUrlHelper.GetMaterialId(content), NewsUrlHelper.GetSlug(content), "news"),
            "article" => (ArticleUrlHelper.GetMaterialId(content), ArticleUrlHelper.GetSlug(content), "article"),
            "review" => (ReviewUrlHelper.GetMaterialId(content), ReviewUrlHelper.GetSlug(content), "review"),
            _ => (null, null, null)
        };
        if (prefix is null
            || int.TryParse(materialId, NumberStyles.Integer, CultureInfo.InvariantCulture, out _) is false
            || string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        return $"/{prefix}/{materialId}/{slug}/";
    }

    private string Absolute(string path) =>
        $"{Request.Scheme}://{Request.Host}{Request.PathBase}{path}";

    private ContentResult Xml(XDocument document) =>
        Content(document.ToString(SaveOptions.None), "application/xml", Encoding.UTF8);

    private sealed record SitemapEntry(string Path, DateTime? LastModified);
}
