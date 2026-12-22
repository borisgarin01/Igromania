using System;
using System.Collections.Generic;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Home;
using Igromania.Web.ViewModels.Listing;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

public class ContentListingController : Controller
{
    private static readonly Dictionary<string, string> CategoryTitles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["igrovyie-novosti"] = "Игровые новости",
        ["novosti-kompanij"] = "Новости компаний",
        ["industriya"] = "Индустрия",
        ["kino_i_serialy"] = "Кино и сериалы",
        ["kibersport"] = "Киберспорт",
        ["zheleznyie-novosti"] = "Железные новости",
        ["zheleznyij-tseh"] = "Железный цех",
        ["spets"] = "Спец",
        ["v-razrabotke"] = "Игры в разработке",
        ["osoboe-mnenie"] = "Особое мнение",
        ["prevyu"] = "Превью",
        ["rukovodstva"] = "Руководства",
        ["kompyuternye-kluby"] = "Компьютерные клубы",
        ["luchshie-igry-i-itogi-2026"] = "Лучшие игры и итоги 2026"
    };

    private static readonly Dictionary<string, string> TagNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["fanatyi"] = "фанаты",
        ["igryi"] = "игры",
        ["industriya"] = "индустрия",
        ["kibersport"] = "киберспорт",
        ["kino"] = "кино",
        ["trejler"] = "трейлер",
        ["video"] = "видео",
        ["zhelezo"] = "железо"
    };

    private readonly IPublishedContentQuery _contentQuery;
    private readonly HomeViewModelFactory _homeViewModelFactory;

    public ContentListingController(IPublishedContentQuery contentQuery, HomeViewModelFactory homeViewModelFactory)
    {
        _contentQuery = contentQuery;
        _homeViewModelFactory = homeViewModelFactory;
    }

    [HttpGet("news")]
    public IActionResult News() => Build("Новости", ContentType("new"));

    [HttpGet("articles")]
    public IActionResult Articles() => Build("Статьи", ContentType("article"));

    [HttpGet("reviews")]
    public IActionResult Reviews() => Build("Обзоры", ContentType("review"));

    [HttpGet("games")]
    public IActionResult Games() => Build("Игры", ContentType("game"));

    [HttpGet("igrovyie-novosti")]
    [HttpGet("novosti-kompanij")]
    [HttpGet("industriya")]
    [HttpGet("kino_i_serialy")]
    [HttpGet("kibersport")]
    [HttpGet("zheleznyie-novosti")]
    [HttpGet("zheleznyij-tseh")]
    [HttpGet("spets")]
    [HttpGet("v-razrabotke")]
    [HttpGet("osoboe-mnenie")]
    [HttpGet("prevyu")]
    [HttpGet("rukovodstva")]
    [HttpGet("kompyuternye-kluby")]
    [HttpGet("luchshie-igry-i-itogi-2026")]
    public IActionResult Category()
    {
        string slug = Request.Path.Value?.Trim('/') ?? string.Empty;
        if (CategoryTitles.TryGetValue(slug, out string title) is false)
        {
            return NotFound();
        }

        string normalizedUrl = "/" + slug + "/";
        IEnumerable<IPublishedContent> items = AllContent()
            .Where(content => content.ContentType.Alias is "new" or "article")
            .Where(content =>
                string.Equals(content.Value<string>("categoryUrl"), normalizedUrl, StringComparison.OrdinalIgnoreCase)
                || string.Equals(content.Value<string>("category"), title, StringComparison.OrdinalIgnoreCase));

        return Build(title, items);
    }

    [HttpGet("tags/{tag}")]
    public IActionResult Tag(string tag)
    {
        if (TagNames.TryGetValue(tag, out string tagName) is false)
        {
            return NotFound();
        }

        IEnumerable<IPublishedContent> items = AllContent()
            .Where(content => content.ContentType.Alias is "new" or "review" or "article")
            .Where(content =>
                content.Value<IEnumerable<string>>("tags")?.Any(value =>
                    string.Equals(value, tagName, StringComparison.OrdinalIgnoreCase)) == true);

        return Build("#" + tagName, items);
    }

    private IEnumerable<IPublishedContent> ContentType(string alias) =>
        AllContent().Where(content => content.ContentType.Alias == alias);

    private IEnumerable<IPublishedContent> AllContent() =>
        _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf());

    private IActionResult Build(string title, IEnumerable<IPublishedContent> contents)
    {
        IPublishedContent home = _contentQuery.ContentAtRoot()
            .FirstOrDefault(item => item.ContentType.Alias == HomeContentAliases.HomePageContentType);
        HomeViewModel site = home is null
            ? _homeViewModelFactory.CreateFromSnapshot()
            : _homeViewModelFactory.Create(home);

        HeadViewModel head = site.Head;
        head.Title = $"{title} — Игромания";
        head.OgTitle = title;
        head.CanonicalUrl = Request.Path.Value;

        List<ContentListingItemViewModel> items = contents
            .OrderByDescending(content => content.UpdateDate)
            .Select(content => new ContentListingItemViewModel
            {
                Id = content.Id,
                Title = content.Name,
                Url = ContentUrlHelper.GetPath(content),
                ImageUrl = content.Value<string>("coverImageUrl"),
                Category = content.Value<string>("category"),
                Date = content.Value<string>("newsDate")
                       ?? content.Value<string>("reviewDate")
                       ?? content.Value<string>("articleDate"),
                Author = content.Value<string>("author")
            })
            .ToList();

        return View("~/Views/Listing.cshtml", new ContentListingViewModel
        {
            Head = head,
            Header = site.Header,
            Sidebar = site.Sidebar,
            Footer = site.Footer,
            MobileNavigation = site.MobileNavigation,
            Title = title,
            Items = items
        });
    }
}
