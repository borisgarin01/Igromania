using System;
using System.Linq;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.Live;
using Igromania.Web.ViewModels.Review;
using Igromania.Web.ViewModels.Live;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

[Route("review")]
public class ReviewRouteController : Controller
{
    private readonly IPublishedContentQuery _contentQuery;
    private readonly ReviewViewModelFactory _reviewViewModelFactory;
    private readonly LiveContentClient _liveContentClient;
    private readonly LiveMaterialViewModelFactory _liveMaterialViewModelFactory;

    public ReviewRouteController(
        IPublishedContentQuery contentQuery,
        ReviewViewModelFactory reviewViewModelFactory,
        LiveContentClient liveContentClient,
        LiveMaterialViewModelFactory liveMaterialViewModelFactory)
    {
        _contentQuery = contentQuery;
        _reviewViewModelFactory = reviewViewModelFactory;
        _liveContentClient = liveContentClient;
        _liveMaterialViewModelFactory = liveMaterialViewModelFactory;
    }

    [HttpGet("{materialId:int}/{slug?}")]
    public async Task<IActionResult> Index(int materialId, string slug = null)
    {
        IPublishedContent content = _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .FirstOrDefault(item =>
                item.ContentType.Alias == ReviewContentAliases.ContentType
                && string.Equals(
                    ReviewUrlHelper.GetMaterialId(item),
                    materialId.ToString(),
                    StringComparison.Ordinal));
        if (content is null)
        {
            LiveMaterial live = await _liveContentClient.GetMaterialAsync("review", materialId);
            if (live is null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(slug) || string.Equals(slug, live.Slug, StringComparison.OrdinalIgnoreCase) is false)
            {
                return RedirectPermanent($"/review/{materialId}/{live.Slug}/");
            }

            return View("~/Views/LiveMaterial.cshtml", _liveMaterialViewModelFactory.Create(live, "review"));
        }

        string canonicalSlug = ReviewUrlHelper.GetSlug(content);
        if (string.IsNullOrWhiteSpace(slug) || string.Equals(slug, canonicalSlug, StringComparison.OrdinalIgnoreCase) is false)
        {
            return RedirectPermanent(ReviewUrlHelper.GetPath(content));
        }

        return View("~/Views/Review.cshtml", _reviewViewModelFactory.Create(content));
    }
}
