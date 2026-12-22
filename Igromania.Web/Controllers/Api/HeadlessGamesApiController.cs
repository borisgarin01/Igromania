using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Igromania.Web.Games;
using Igromania.Web.Headless;
using Igromania.Web.ViewModels.Game;
using Igromania.Web.ViewModels.Headless;
using Microsoft.AspNetCore.Mvc;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/headless/v1/games")]
public sealed class HeadlessGamesApiController : ControllerBase
{
    private readonly GameCatalog _gameCatalog;

    public HeadlessGamesApiController(GameCatalog gameCatalog)
    {
        _gameCatalog = gameCatalog;
    }

    [HttpGet]
    public ActionResult<PagedResponse<HeadlessGameSummary>> GetList(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = HeadlessPaging.DefaultPageSize,
        [FromQuery] string q = null,
        [FromQuery] string genre = null,
        [FromQuery] string platform = null,
        [FromQuery] string sort = "name_asc")
    {
        if (HeadlessPaging.IsValid(page, pageSize) is false)
        {
            return BadRequest(new { message = "page должен быть >= 1, pageSize — от 1 до 100." });
        }

        IEnumerable<GameEntry> query = _gameCatalog.All;
        if (string.IsNullOrWhiteSpace(q) is false)
        {
            string search = q.Trim();
            query = query.Where(game =>
                Contains(game.Name, search)
                || Contains(game.Description, search)
                || game.Genres.Any(value => Contains(value, search))
                || game.Platforms.Any(value => Contains(value, search)));
        }

        if (string.IsNullOrWhiteSpace(genre) is false)
        {
            query = query.Where(game => game.Genres.Any(value => string.Equals(value, genre.Trim(), StringComparison.OrdinalIgnoreCase)));
        }

        if (string.IsNullOrWhiteSpace(platform) is false)
        {
            query = query.Where(game => game.Platforms.Any(value => string.Equals(value, platform.Trim(), StringComparison.OrdinalIgnoreCase)));
        }

        IEnumerable<GameEntry> ordered;
        switch ((sort ?? "name_asc").Trim().ToLowerInvariant())
        {
            case "name_asc":
                ordered = query.OrderBy(game => game.Name, StringComparer.OrdinalIgnoreCase);
                break;
            case "name_desc":
                ordered = query.OrderByDescending(game => game.Name, StringComparer.OrdinalIgnoreCase);
                break;
            case "rating_desc":
                ordered = query.OrderByDescending(game => game.Mark ?? -1).ThenBy(game => game.Name, StringComparer.OrdinalIgnoreCase);
                break;
            case "rating_asc":
                ordered = query.OrderBy(game => game.Mark ?? double.MaxValue).ThenBy(game => game.Name, StringComparer.OrdinalIgnoreCase);
                break;
            default:
                return BadRequest(new { message = "Неизвестный sort. Доступны: name_asc, name_desc, rating_desc, rating_asc." });
        }

        List<GameEntry> all = ordered.ToList();
        List<HeadlessGameSummary> items = all
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToSummary)
            .ToList();
        Response.Headers["X-Total-Count"] = all.Count.ToString(CultureInfo.InvariantCulture);
        return Ok(HeadlessPaging.Create(items, page, pageSize, all.Count));
    }

    [HttpGet("{id:int}")]
    public ActionResult<HeadlessGameDetail> Get(int id)
    {
        GameEntry game = _gameCatalog.Find(id);
        return game is null ? NotFound() : Ok(ToDetail(game));
    }

    [HttpGet("slug/{slug}")]
    public ActionResult<HeadlessGameDetail> GetBySlug(string slug)
    {
        GameEntry game = _gameCatalog.FindBySlug(slug);
        return game is null ? NotFound() : Ok(ToDetail(game));
    }

    private static HeadlessGameSummary ToSummary(GameEntry game) => new()
    {
        Id = game.Id,
        Slug = game.Slug,
        Name = game.Name,
        Description = game.Description,
        Url = $"/game/{game.Id}/{game.Slug}/",
        ImageUrl = game.ImageUrl,
        ReleaseDate = game.ReleaseDate,
        ReleaseYear = game.ReleaseYear,
        Rating = game.Mark,
        Genres = game.Genres,
        Platforms = game.Platforms,
        Developers = game.Developers,
        Publishers = game.Publishers
    };

    private static HeadlessGameDetail ToDetail(GameEntry game) => new()
    {
        Id = game.Id,
        Slug = game.Slug,
        Name = game.Name,
        Description = game.Description,
        Url = $"/game/{game.Id}/{game.Slug}/",
        ImageUrl = game.ImageUrl,
        ReleaseDate = game.ReleaseDate,
        ReleaseYear = game.ReleaseYear,
        Rating = game.Mark,
        Genres = game.Genres,
        Platforms = game.Platforms,
        Developers = game.Developers,
        Publishers = game.Publishers,
        Reviews = game.Reviews
            .Select(review => new HeadlessGameReview
            {
                Id = review.Id,
                Title = review.Title,
                Slug = review.Slug,
                Url = $"/review/{review.Id}/{review.Slug}/",
                Rating = review.Mark
            })
            .ToList()
    };

    private static bool Contains(string value, string search) =>
        string.IsNullOrEmpty(value) is false && value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
}
