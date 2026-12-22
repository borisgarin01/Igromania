using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Article;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;

namespace Igromania.Web.Controllers;

public class ArticleController : RenderController
{
    private readonly ArticleViewModelFactory _articleViewModelFactory;

    public ArticleController(
        ILogger<RenderController> logger,
        ICompositeViewEngine compositeViewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        ArticleViewModelFactory articleViewModelFactory)
        : base(logger, compositeViewEngine, umbracoContextAccessor)
    {
        _articleViewModelFactory = articleViewModelFactory;
    }

    public override IActionResult Index()
    {
        string canonicalPath = ArticleUrlHelper.GetPath(CurrentPage);
        if (canonicalPath.StartsWith("/article/", System.StringComparison.OrdinalIgnoreCase))
        {
            return RedirectPermanent(canonicalPath);
        }

        return CurrentTemplate(_articleViewModelFactory.Create(CurrentPage));
    }
}
