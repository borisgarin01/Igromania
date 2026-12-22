using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/home")]
public sealed class HomeApiController : ControllerBase
{
    private readonly IPublishedContentQuery _contentQuery;
    private readonly HomeViewModelFactory _homeViewModelFactory;

    public HomeApiController(IPublishedContentQuery contentQuery, HomeViewModelFactory homeViewModelFactory)
    {
        _contentQuery = contentQuery;
        _homeViewModelFactory = homeViewModelFactory;
    }

    [HttpGet]
    public ActionResult<HomeViewModel> Get()
    {
        IPublishedContent home = _contentQuery.ContentAtRoot()
            .FirstOrDefault(content => content.ContentType.Alias == HomeContentAliases.HomePageContentType);
        if (home is null)
        {
            return NotFound();
        }

        HomeViewModel model = _homeViewModelFactory.Create(home);
        model.NextData = null;
        return Ok(model);
    }
}
