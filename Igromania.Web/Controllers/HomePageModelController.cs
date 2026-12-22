using Igromania.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;

namespace Igromania.Web.Controllers;

public class HomePageModelController : RenderController
{
    private readonly HomeViewModelFactory _homeViewModelFactory;

    public HomePageModelController(
        ILogger<RenderController> logger,
        ICompositeViewEngine compositeViewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        HomeViewModelFactory homeViewModelFactory)
        : base(logger, compositeViewEngine, umbracoContextAccessor)
    {
        _homeViewModelFactory = homeViewModelFactory;
    }

    public override IActionResult Index()
    {
        return CurrentTemplate(_homeViewModelFactory.Create(CurrentPage));
    }
}
