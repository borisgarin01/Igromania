using System;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.News;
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

    public NewsRouteController(
        IPublishedContentQuery contentQuery,
        NewsViewModelFactory newsViewModelFactory)
    {
        _contentQuery = contentQuery;
        _newsViewModelFactory = newsViewModelFactory;
    }

    [HttpGet("{materialId:int}/{slug?}")]
    public IActionResult Index(int materialId, string slug = null)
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
            return NotFound();
        }

        string canonicalSlug = NewsUrlHelper.GetSlug(content);
        if (string.IsNullOrWhiteSpace(slug) || string.Equals(slug, canonicalSlug, StringComparison.OrdinalIgnoreCase) is false)
        {
            return RedirectPermanent(NewsUrlHelper.GetPath(content));
        }

        return View("~/Views/New.cshtml", _newsViewModelFactory.Create(content));
    }
}
