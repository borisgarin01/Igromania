using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.Games;
using Igromania.Web.Headless;
using Igromania.Web.ViewModels.Game;
using Igromania.Web.ViewModels.Home;
using Igromania.Web.ViewModels.Listing;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

public class ContentListingController : Controller
{
    private const int ListingPageSize = 18;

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

    public static IReadOnlyCollection<string> RubricSlugs => CategoryTitles.Keys;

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
    private readonly GameCatalog _gameCatalog;

    public ContentListingController(
        IPublishedContentQuery contentQuery,
        HomeViewModelFactory homeViewModelFactory,
        GameCatalog gameCatalog)
    {
        _contentQuery = contentQuery;
        _homeViewModelFactory = homeViewModelFactory;
        _gameCatalog = gameCatalog;
    }

    [HttpGet("news")]
    public IActionResult News() => Build("Новости", ContentType("new"));

    [HttpGet("articles")]
    public IActionResult Articles() => Build("Статьи", ContentType("article"));

    [HttpGet("reviews")]
    public IActionResult Reviews()
    {
        IEnumerable<IPublishedContent> items = ContentType("review");
        bool highRated = string.Equals(
            Request.Query["rating"].ToString(),
            "high",
            StringComparison.OrdinalIgnoreCase);
        if (highRated)
        {
            items = items.Where(content =>
                decimal.TryParse(
                    content.Value<string>("rating"),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal rating) && rating >= 8m);
        }

        return Build("Обзоры", items, showRatingFilter: true, ratingFilter: highRated ? "high" : null);
    }

    [HttpGet("games")]
    public IActionResult Games(
        [FromQuery] string q = null,
        [FromQuery] string genre = null,
        [FromQuery] string platform = null)
    {
        IEnumerable<GameEntry> games = _gameCatalog.All;
        if (string.IsNullOrWhiteSpace(q) is false)
        {
            string search = q.Trim();
            games = games.Where(game =>
                Contains(game.Name, search)
                || Contains(game.Description, search)
                || game.Genres.Any(value => Contains(value, search))
                || game.Platforms.Any(value => Contains(value, search)));
        }

        if (string.IsNullOrWhiteSpace(genre) is false)
        {
            games = games.Where(game =>
                game.Genres.Any(value => string.Equals(value, genre.Trim(), StringComparison.OrdinalIgnoreCase)));
        }

        if (string.IsNullOrWhiteSpace(platform) is false)
        {
            games = games.Where(game =>
                game.Platforms.Any(value => string.Equals(value, platform.Trim(), StringComparison.OrdinalIgnoreCase)));
        }

        List<ContentListingItemViewModel> items = games
            .OrderByDescending(game => game.ReleaseYear)
            .ThenBy(game => game.Name)
            .Select(game => new ContentListingItemViewModel
            {
                Id = game.Id,
                Title = game.Name,
                Url = $"/game/{game.Id}/{game.Slug}/",
                ImageUrl = game.ImageUrl,
                Category = string.Join(", ", game.Genres.Take(2)),
                Date = game.ReleaseDate,
                Author = string.Join(", ", game.Developers)
            })
            .ToList();
        List<string> genres = _gameCatalog.All
            .SelectMany(game => game.Genres)
            .Where(value => string.IsNullOrWhiteSpace(value) is false)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value, StringComparer.Create(new CultureInfo("ru-RU"), true))
            .ToList();
        List<string> platforms = _gameCatalog.All
            .SelectMany(game => game.Platforms)
            .Where(value => string.IsNullOrWhiteSpace(value) is false)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return BuildFromItems("Игры", items, isGamesListing: true, genres: genres, platforms: platforms);
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string q = null)
    {
        string search = q?.Trim() ?? string.Empty;
        IEnumerable<IPublishedContent> contents = Enumerable.Empty<IPublishedContent>();
        if (search.Length > 0)
        {
            contents = AllContent()
                .Where(content => content.ContentType.Alias is "new" or "review" or "article")
                .Where(content =>
                    Contains(content.Value<string>("title") ?? content.Name, search)
                    || Contains(content.Value<string>("description"), search)
                    || Contains(content.Value<string>("author"), search)
                    || (content.Value<IEnumerable<string>>("tags") ?? Enumerable.Empty<string>())
                        .Any(value => Contains(value, search)));
        }

        return Build(search.Length > 0 ? $"Поиск: {search}" : "Поиск", contents);
    }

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
        if (string.IsNullOrWhiteSpace(tag))
        {
            return NotFound();
        }

        IEnumerable<IPublishedContent> contents = AllContent()
            .Where(content => content.ContentType.Alias is "new" or "review" or "article")
            .ToList();
        string tagName = TagNames.TryGetValue(tag, out string knownName)
            ? knownName
            : contents
                .SelectMany(content => content.Value<IEnumerable<string>>("tags") ?? Enumerable.Empty<string>())
                .FirstOrDefault(value => string.Equals(value, tag, StringComparison.OrdinalIgnoreCase));
        if (string.IsNullOrWhiteSpace(tagName))
        {
            return NotFound();
        }

        IEnumerable<IPublishedContent> items = contents
            .Where(content =>
                content.Value<IEnumerable<string>>("tags")?.Any(value =>
                    string.Equals(value, tagName, StringComparison.OrdinalIgnoreCase)) == true);

        return Build("#" + tagName, items);
    }

    [HttpGet("authors/{id:int}")]
    public IActionResult Author(int id)
    {
        string authorUrl = $"/authors/{id}/";
        List<IPublishedContent> items = AllContent()
            .Where(content => content.ContentType.Alias is "new" or "review" or "article")
            .Where(content => string.Equals(
                content.Value<string>("authorUrl")?.Trim().TrimEnd('/'),
                authorUrl.TrimEnd('/'),
                StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (items.Count == 0)
        {
            return NotFound();
        }

        string authorName = items
            .Select(content => content.Value<string>("author"))
            .FirstOrDefault(name => string.IsNullOrWhiteSpace(name) is false) ?? "Автор";
        return Build(authorName, items);
    }

    private IEnumerable<IPublishedContent> ContentType(string alias) =>
        AllContent().Where(content => content.ContentType.Alias == alias);

    private IEnumerable<IPublishedContent> AllContent() =>
        _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf());

    private IActionResult Build(
        string title,
        IEnumerable<IPublishedContent> contents,
        bool showRatingFilter = false,
        string ratingFilter = null)
    {
        List<ContentListingItemViewModel> items = contents
            .OrderByDescending(HeadlessContentService.GetSortDate)
            .ThenByDescending(content => content.Id)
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

        return BuildFromItems(title, items, showRatingFilter, ratingFilter);
    }

    private IActionResult BuildFromItems(
        string title,
        IReadOnlyList<ContentListingItemViewModel> allItems,
        bool showRatingFilter = false,
        string ratingFilter = null,
        bool isGamesListing = false,
        IReadOnlyList<string> genres = null,
        IReadOnlyList<string> platforms = null)
    {
        string rawPage = Request.Query["page"].ToString();
        if (string.IsNullOrWhiteSpace(rawPage) is false
            && (int.TryParse(rawPage, NumberStyles.None, CultureInfo.InvariantCulture, out int parsedPage) is false
                || parsedPage < 1))
        {
            return BadRequest(new { message = "Некорректный номер страницы." });
        }

        int page = int.TryParse(rawPage, NumberStyles.None, CultureInfo.InvariantCulture, out int requestedPage)
            ? requestedPage
            : 1;
        int totalItems = allItems.Count;
        int totalPages = totalItems == 0
            ? 0
            : (int)Math.Ceiling(totalItems / (double)ListingPageSize);
        List<ContentListingItemViewModel> items = totalItems == 0 || page > totalPages
            ? new List<ContentListingItemViewModel>()
            : allItems
                .Skip((page - 1) * ListingPageSize)
                .Take(ListingPageSize)
                .ToList();

        IPublishedContent home = _contentQuery.ContentAtRoot()
            .FirstOrDefault(item => item.ContentType.Alias == HomeContentAliases.HomePageContentType);
        HomeViewModel site = home is null
            ? _homeViewModelFactory.CreateFromSnapshot()
            : _homeViewModelFactory.Create(home);

        HeadViewModel head = site.Head;
        head.Title = $"{title} — Игромания";
        head.OgTitle = title;
        head.CanonicalUrl = page > 1
            ? $"{Request.Path.Value}?page={page}"
            : Request.Path.Value;

        return View("~/Views/Listing.cshtml", new ContentListingViewModel
        {
            Head = head,
            Header = site.Header,
            Sidebar = site.Sidebar,
            Footer = site.Footer,
            MobileNavigation = site.MobileNavigation,
            Title = title,
            Items = items,
            BasePath = Request.Path.Value ?? "/",
            Page = page,
            PageSize = ListingPageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            ShowRatingFilter = showRatingFilter,
            RatingFilter = ratingFilter,
            IsGamesListing = isGamesListing,
            SearchQuery = Request.Query["q"].ToString(),
            IsSearch = string.Equals(
                Request.Path.Value?.TrimEnd('/'),
                "/search",
                StringComparison.OrdinalIgnoreCase),
            Genre = Request.Query["genre"].ToString(),
            Platform = Request.Query["platform"].ToString(),
            Genres = genres ?? Array.Empty<string>(),
            Platforms = platforms ?? Array.Empty<string>()
        });
    }

    private static bool Contains(string value, string search) =>
        string.IsNullOrEmpty(value) is false
        && value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
}
