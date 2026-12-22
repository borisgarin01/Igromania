using System;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.Info;
using Igromania.Web.ViewModels.Home;
using Igromania.Web.ViewModels.Info;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

public sealed class InfoPageController : Controller
{
    private readonly InfoPageCatalog _catalog;
    private readonly HomeViewModelFactory _homeViewModelFactory;
    private readonly IPublishedContentQuery _contentQuery;

    public InfoPageController(
        InfoPageCatalog catalog,
        HomeViewModelFactory homeViewModelFactory,
        IPublishedContentQuery contentQuery)
    {
        _catalog = catalog;
        _homeViewModelFactory = homeViewModelFactory;
        _contentQuery = contentQuery;
    }

    [HttpGet("ad")]
    public IActionResult Advertising() => Render("/ad/");

    [HttpGet("agreement")]
    public IActionResult Agreement() => Render("/agreement/");

    [HttpGet("privacy")]
    public IActionResult Privacy() => Render("/privacy/");

    [HttpGet("recommendations")]
    public IActionResult Recommendations() => Render("/recommendations/");

    [HttpGet("technical-requirements/igromania")]
    public IActionResult TechnicalRequirements() => Render("/technical-requirements/igromania/");

    [HttpGet("technical-requirements/igromania/en")]
    public IActionResult TechnicalRequirementsEnglish() => Render("/technical-requirements/igromania/en/");

    [HttpGet("plots/{slug}")]
    public IActionResult Plot(string slug)
    {
        PlotEntry plot = _catalog.FindPlot(slug);
        if (plot is null)
        {
            return NotFound();
        }

        (HomeViewModel site, HeadViewModel head) = CreateSite();
        string canonicalPath = $"/plots/{plot.Slug}/";
        head.Title = $"{plot.Title} — Игромания";
        head.Description = string.IsNullOrWhiteSpace(plot.Text) ? plot.Title : plot.Text;
        head.OgTitle = plot.Title;
        head.OgDescription = head.Description;
        head.OgImage = plot.ImageUrl;
        head.OgUrl = canonicalPath;
        head.CanonicalUrl = canonicalPath;

        return View("~/Views/Plot.cshtml", new PlotPageViewModel
        {
            Head = head,
            Header = site.Header,
            Sidebar = site.Sidebar,
            Footer = site.Footer,
            MobileNavigation = site.MobileNavigation,
            Plot = plot
        });
    }

    private IActionResult Render(string path)
    {
        InfoPageEntry page = _catalog.Find(path);
        if (page is null)
        {
            return NotFound();
        }

        (HomeViewModel site, HeadViewModel head) = CreateSite();
        head.Title = page.Title;
        head.Description = page.Description;
        head.OgTitle = page.Title;
        head.OgDescription = page.Description;
        head.OgImage = string.Empty;
        head.OgUrl = Request.Path.Value ?? path;
        head.CanonicalUrl = Request.Path.Value ?? path;

        return View("~/Views/InfoPage.cshtml", new InfoPageViewModel
        {
            Head = head,
            Header = site.Header,
            Sidebar = site.Sidebar,
            Footer = site.Footer,
            MobileNavigation = site.MobileNavigation,
            Page = page
        });
    }

    private (HomeViewModel Site, HeadViewModel Head) CreateSite()
    {
        IPublishedContent home = _contentQuery.ContentAtRoot()
            .FirstOrDefault(item => item.ContentType.Alias == HomeContentAliases.HomePageContentType);
        HomeViewModel site = home is null
            ? _homeViewModelFactory.CreateFromSnapshot()
            : _homeViewModelFactory.Create(home);
        return (site, site.Head);
    }
}
