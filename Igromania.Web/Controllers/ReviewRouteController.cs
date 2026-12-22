using System;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Review;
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

    public ReviewRouteController(
        IPublishedContentQuery contentQuery,
        ReviewViewModelFactory reviewViewModelFactory)
    {
        _contentQuery = contentQuery;
        _reviewViewModelFactory = reviewViewModelFactory;
    }

    [HttpGet("{materialId:int}/{slug?}")]
    public IActionResult Index(int materialId, string slug = null)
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
            return NotFound();
        }

        string canonicalSlug = ReviewUrlHelper.GetSlug(content);
        if (string.IsNullOrWhiteSpace(slug) || string.Equals(slug, canonicalSlug, StringComparison.OrdinalIgnoreCase) is false)
        {
            return RedirectPermanent(ReviewUrlHelper.GetPath(content));
        }

        return View("~/Views/Review.cshtml", _reviewViewModelFactory.Create(content));
    }
}
