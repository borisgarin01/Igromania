using System;
using System.Linq;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.Live;
using Igromania.Web.ViewModels.Article;
using Igromania.Web.ViewModels.Live;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

[Route("article")]
public class ArticleRouteController : Controller
{
    private readonly IPublishedContentQuery _contentQuery;
    private readonly ArticleViewModelFactory _articleViewModelFactory;
    private readonly LiveContentClient _liveContentClient;
    private readonly LiveMaterialViewModelFactory _liveMaterialViewModelFactory;

    public ArticleRouteController(
        IPublishedContentQuery contentQuery,
        ArticleViewModelFactory articleViewModelFactory,
        LiveContentClient liveContentClient,
        LiveMaterialViewModelFactory liveMaterialViewModelFactory)
    {
        _contentQuery = contentQuery;
        _articleViewModelFactory = articleViewModelFactory;
        _liveContentClient = liveContentClient;
        _liveMaterialViewModelFactory = liveMaterialViewModelFactory;
    }

    [HttpGet("{materialId:int}/{slug?}")]
    public async Task<IActionResult> Index(int materialId, string slug = null)
    {
        IPublishedContent content = _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .FirstOrDefault(item =>
                item.ContentType.Alias == ArticleContentAliases.ContentType
                && string.Equals(
                    ArticleUrlHelper.GetMaterialId(item),
                    materialId.ToString(),
                    StringComparison.Ordinal));
        if (content is null)
        {
            LiveMaterial live = await _liveContentClient.GetMaterialAsync("article", materialId);
            if (live is null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(slug) || string.Equals(slug, live.Slug, StringComparison.OrdinalIgnoreCase) is false)
            {
                return RedirectPermanent($"/article/{materialId}/{live.Slug}/");
            }

            return View("~/Views/LiveMaterial.cshtml", _liveMaterialViewModelFactory.Create(live, "article"));
        }

        string canonicalSlug = ArticleUrlHelper.GetSlug(content);
        if (string.IsNullOrWhiteSpace(slug) || string.Equals(slug, canonicalSlug, StringComparison.OrdinalIgnoreCase) is false)
        {
            return RedirectPermanent(ArticleUrlHelper.GetPath(content));
        }

        return View("~/Views/Article.cshtml", _articleViewModelFactory.Create(content));
    }
}
