using System.Linq;
using Igromania.Web.Games;
using Igromania.Web.Headless;
using Igromania.Web.Info;
using Microsoft.AspNetCore.Mvc;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/headless/v1")]
public sealed class HeadlessDiscoveryApiController : ControllerBase
{
    private readonly HeadlessContentService _contentService;
    private readonly GameCatalog _gameCatalog;
    private readonly InfoPageCatalog _pageCatalog;

    public HeadlessDiscoveryApiController(
        HeadlessContentService contentService,
        GameCatalog gameCatalog,
        InfoPageCatalog pageCatalog)
    {
        _contentService = contentService;
        _gameCatalog = gameCatalog;
        _pageCatalog = pageCatalog;
    }

    [HttpGet("")]
    public IActionResult Get()
    {
        int news = _contentService.All(HeadlessContentService.NewsAlias).Count;
        int reviews = _contentService.All(HeadlessContentService.ReviewAlias).Count;
        int articles = _contentService.All(HeadlessContentService.ArticleAlias).Count;
        return Ok(new
        {
            name = "Igromania Headless API",
            version = "v1",
            readOnly = true,
            baseUrl = "/api/headless/v1",
            contentTypes = new object[]
            {
                new { type = "news", count = news, list = "/api/headless/v1/news", detail = "/api/headless/v1/news/{materialId}", slugDetail = "/api/headless/v1/news/slug/{slug}" },
                new { type = "reviews", count = reviews, list = "/api/headless/v1/reviews", detail = "/api/headless/v1/reviews/{materialId}", slugDetail = "/api/headless/v1/reviews/slug/{slug}" },
                new { type = "articles", count = articles, list = "/api/headless/v1/articles", detail = "/api/headless/v1/articles/{materialId}", slugDetail = "/api/headless/v1/articles/slug/{slug}" }
            },
            games = new { count = _gameCatalog.All.Count, list = "/api/headless/v1/games", detail = "/api/headless/v1/games/{id}", slugDetail = "/api/headless/v1/games/slug/{slug}" },
            pages = new { count = _pageCatalog.Pages.Count, list = "/api/headless/v1/pages", detail = "/api/headless/v1/pages/{path}" },
            plots = new { count = _pageCatalog.Plots.Count, list = "/api/headless/v1/plots", detail = "/api/headless/v1/plots/{slug}" },
            listQuery = new
            {
                content = "page, pageSize, q, category, tag, authorId, sort=date_desc|date_asc|title_asc|title_desc",
                games = "page, pageSize, q, genre, platform, sort=name_asc|name_desc|rating_desc|rating_asc"
            }
        });
    }
}
