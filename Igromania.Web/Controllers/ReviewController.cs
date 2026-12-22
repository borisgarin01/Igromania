using Igromania.Web.ViewModels.Review;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;

namespace Igromania.Web.Controllers;

public class ReviewController : RenderController
{
    private readonly ReviewViewModelFactory _reviewViewModelFactory;

    public ReviewController(
        ILogger<RenderController> logger,
        ICompositeViewEngine compositeViewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        ReviewViewModelFactory reviewViewModelFactory)
        : base(logger, compositeViewEngine, umbracoContextAccessor)
    {
        _reviewViewModelFactory = reviewViewModelFactory;
    }

    public override IActionResult Index()
    {
        string canonicalPath = Igromania.Web.Cms.ReviewUrlHelper.GetPath(CurrentPage);
        if (canonicalPath.StartsWith("/review/", System.StringComparison.OrdinalIgnoreCase))
        {
            return RedirectPermanent(canonicalPath);
        }

        return CurrentTemplate(_reviewViewModelFactory.Create(CurrentPage));
    }
}
