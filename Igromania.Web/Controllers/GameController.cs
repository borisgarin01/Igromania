using System;
using System.Linq;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.Games;
using Igromania.Web.Live;
using Igromania.Web.ViewModels.Game;
using Igromania.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

public sealed class GameController : Controller
{
    private readonly GameCatalog _gameCatalog;
    private readonly HomeViewModelFactory _homeViewModelFactory;
    private readonly IPublishedContentQuery _contentQuery;
    private readonly LiveContentClient _liveContentClient;

    public GameController(
        GameCatalog gameCatalog,
        HomeViewModelFactory homeViewModelFactory,
        IPublishedContentQuery contentQuery,
        LiveContentClient liveContentClient)
    {
        _gameCatalog = gameCatalog;
        _homeViewModelFactory = homeViewModelFactory;
        _contentQuery = contentQuery;
        _liveContentClient = liveContentClient;
    }

    [HttpGet("game/{id:int}/{slug?}")]
    public async Task<IActionResult> Index(int id, string slug = null)
    {
        GameEntry game = _gameCatalog.Find(id);
        if (game is null)
        {
            LiveGame liveGame = await _liveContentClient.GetGameAsync(id);
            if (liveGame is null)
            {
                return NotFound();
            }

            game = new GameEntry
            {
                Id = liveGame.Id,
                Slug = liveGame.Slug ?? string.Empty,
                Name = liveGame.Name ?? string.Empty,
                Description = liveGame.Description ?? string.Empty,
                ImageUrl = liveGame.Image?.Origin ?? string.Empty,
                ImageThumb = liveGame.Image?.Thumb ?? string.Empty,
                ReleaseDate = liveGame.ReleaseDate?.String ?? string.Empty,
                ReleaseYear = (liveGame.ReleaseDate?.Date ?? string.Empty).Length >= 4
                    ? liveGame.ReleaseDate.Date[..4]
                    : string.Empty,
                Mark = liveGame.Mark,
                Genres = liveGame.Genres.Select(item => item.Name).Where(name => string.IsNullOrWhiteSpace(name) is false).ToList(),
                Platforms = liveGame.Platforms.Select(item => item.Name).Where(name => string.IsNullOrWhiteSpace(name) is false).ToList(),
                Developers = liveGame.Developers.Select(item => item.Name).Where(name => string.IsNullOrWhiteSpace(name) is false).ToList(),
                Publishers = liveGame.Publishers.Select(item => item.Name).Where(name => string.IsNullOrWhiteSpace(name) is false).ToList()
            };
        }

        string canonicalPath = $"/game/{game.Id}/{game.Slug}/";
        if (string.IsNullOrWhiteSpace(slug) is false
            && string.Equals(slug, game.Slug, StringComparison.OrdinalIgnoreCase) is false)
        {
            return RedirectPermanent(canonicalPath);
        }

        IPublishedContent home = _contentQuery.ContentAtRoot()
            .FirstOrDefault(item => item.ContentType.Alias == HomeContentAliases.HomePageContentType);
        HomeViewModel site = home is null
            ? _homeViewModelFactory.CreateFromSnapshot()
            : _homeViewModelFactory.Create(home);

        HeadViewModel head = site.Head;
        head.Title = $"{game.Name} — Игромания";
        head.Description = game.Description;
        head.OgTitle = game.Name;
        head.OgDescription = game.Description;
        head.OgImage = game.ImageUrl;
        head.OgUrl = canonicalPath;
        head.CanonicalUrl = canonicalPath;
        head.OgType = "article";

        return View("~/Views/Game.cshtml", new GamePageViewModel
        {
            Head = head,
            Header = site.Header,
            Sidebar = site.Sidebar,
            Footer = site.Footer,
            MobileNavigation = site.MobileNavigation,
            Game = game
        });
    }
}
