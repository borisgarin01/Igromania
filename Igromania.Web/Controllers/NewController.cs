using Igromania.Web.Cms;
using Igromania.Web.ViewModels.News;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;

namespace Igromania.Web.Controllers;

public class NewController : RenderController
{
    private readonly NewsViewModelFactory _newsViewModelFactory;

    public NewController(
        ILogger<RenderController> logger,
        ICompositeViewEngine compositeViewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        NewsViewModelFactory newsViewModelFactory)
        : base(logger, compositeViewEngine, umbracoContextAccessor)
    {
        _newsViewModelFactory = newsViewModelFactory;
    }

    public override IActionResult Index()
    {
        string canonicalPath = NewsUrlHelper.GetPath(CurrentPage);
        if (canonicalPath.StartsWith("/news/", System.StringComparison.OrdinalIgnoreCase))
        {
            return RedirectPermanent(canonicalPath);
        }

        return CurrentTemplate(_newsViewModelFactory.Create(CurrentPage));
    }
}
