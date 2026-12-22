using System;
using System.Linq;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.Live;
using Igromania.Web.ViewModels.News;
using Igromania.Web.ViewModels.Live;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

[Route("news")]
public class NewsRouteController : Controller
{
    private readonly IPublishedContentQuery _contentQuery;
    private readonly NewsViewModelFactory _newsViewModelFactory;
    private readonly LiveContentClient _liveContentClient;
    private readonly LiveMaterialViewModelFactory _liveMaterialViewModelFactory;

    public NewsRouteController(
        IPublishedContentQuery contentQuery,
        NewsViewModelFactory newsViewModelFactory,
        LiveContentClient liveContentClient,
        LiveMaterialViewModelFactory liveMaterialViewModelFactory)
    {
        _contentQuery = contentQuery;
        _newsViewModelFactory = newsViewModelFactory;
        _liveContentClient = liveContentClient;
        _liveMaterialViewModelFactory = liveMaterialViewModelFactory;
    }

    [HttpGet("{materialId:int}/{slug?}")]
    public async Task<IActionResult> Index(int materialId, string slug = null)
    {
        IPublishedContent content = _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .FirstOrDefault(item =>
                item.ContentType.Alias == NewsContentAliases.ContentType
                && string.Equals(
                    NewsUrlHelper.GetMaterialId(item),
                    materialId.ToString(),
                    StringComparison.Ordinal));
        if (content is null)
        {
            LiveMaterial live = await _liveContentClient.GetMaterialAsync("news", materialId);
            if (live is null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(slug) || string.Equals(slug, live.Slug, StringComparison.OrdinalIgnoreCase) is false)
            {
                return RedirectPermanent($"/news/{materialId}/{live.Slug}/");
            }

            return View("~/Views/LiveMaterial.cshtml", _liveMaterialViewModelFactory.Create(live, "news"));
        }

        string canonicalSlug = NewsUrlHelper.GetSlug(content);
        if (string.IsNullOrWhiteSpace(slug) || string.Equals(slug, canonicalSlug, StringComparison.OrdinalIgnoreCase) is false)
        {
            return RedirectPermanent(NewsUrlHelper.GetPath(content));
        }

        return View("~/Views/New.cshtml", _newsViewModelFactory.Create(content));
    }
}
