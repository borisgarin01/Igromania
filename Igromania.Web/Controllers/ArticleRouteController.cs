using System;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Article;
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

    public ArticleRouteController(
        IPublishedContentQuery contentQuery,
        ArticleViewModelFactory articleViewModelFactory)
    {
        _contentQuery = contentQuery;
        _articleViewModelFactory = articleViewModelFactory;
    }

    [HttpGet("{materialId:int}/{slug?}")]
    public IActionResult Index(int materialId, string slug = null)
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
            return NotFound();
        }

        string canonicalSlug = ArticleUrlHelper.GetSlug(content);
        if (string.IsNullOrWhiteSpace(slug) || string.Equals(slug, canonicalSlug, StringComparison.OrdinalIgnoreCase) is false)
        {
            return RedirectPermanent(ArticleUrlHelper.GetPath(content));
        }

        return View("~/Views/Article.cshtml", _articleViewModelFactory.Create(content));
    }
}
