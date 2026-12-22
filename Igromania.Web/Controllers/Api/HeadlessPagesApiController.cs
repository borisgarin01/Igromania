using System.Collections.Generic;
using System.Linq;
using Igromania.Web.Headless;
using Igromania.Web.Info;
using Igromania.Web.ViewModels.Headless;
using Igromania.Web.ViewModels.Info;
using Microsoft.AspNetCore.Mvc;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/headless/v1")]
public sealed class HeadlessPagesApiController : ControllerBase
{
    private readonly InfoPageCatalog _catalog;

    public HeadlessPagesApiController(InfoPageCatalog catalog)
    {
        _catalog = catalog;
    }

    [HttpGet("pages")]
    public ActionResult<IReadOnlyList<HeadlessInfoPageSummary>> GetPages() =>
        Ok(_catalog.Pages.Select(ToSummary).ToList());

    [HttpGet("pages/{**path}")]
    public ActionResult<HeadlessInfoPageDetail> GetPage(string path)
    {
        InfoPageEntry page = _catalog.Find(path);
        if (page is null)
        {
            return NotFound();
        }

        HeadlessInfoPageSummary summary = ToSummary(page);
        return Ok(new HeadlessInfoPageDetail
        {
            Slug = summary.Slug,
            Path = summary.Path,
            Title = summary.Title,
            Description = summary.Description,
            Url = summary.Url,
            Html = page.Html
        });
    }

    [HttpGet("plots")]
    public ActionResult<IReadOnlyList<HeadlessPlotSummary>> GetPlots() =>
        Ok(_catalog.Plots.Select(ToSummary).ToList());

    [HttpGet("plots/{slug}")]
    public ActionResult<HeadlessPlotDetail> GetPlot(string slug)
    {
        PlotEntry plot = _catalog.FindPlot(slug);
        if (plot is null)
        {
            return NotFound();
        }

        HeadlessPlotSummary summary = ToSummary(plot);
        return Ok(new HeadlessPlotDetail
        {
            Slug = summary.Slug,
            Title = summary.Title,
            Subtitle = summary.Subtitle,
            Text = summary.Text,
            ImageUrl = summary.ImageUrl,
            Url = summary.Url,
            Pubdate = summary.Pubdate,
            PartnerName = summary.PartnerName,
            MaterialCount = summary.MaterialCount,
            PartnerLink = plot.PartnerLink,
            PartnerLogo = plot.PartnerLogo,
            Materials = plot.Materials.Select(material => new HeadlessPlotMaterial
            {
                Id = material.Id,
                Type = material.Type,
                Title = material.Title,
                Url = material.Url,
                Description = material.Description,
                ImageUrl = material.ImageUrl,
                Date = material.Date,
                Author = material.Author
            }).ToList()
        });
    }

    private static HeadlessInfoPageSummary ToSummary(InfoPageEntry page) => new()
    {
        Slug = page.Path.Trim('/'),
        Path = page.Path,
        Title = page.Title,
        Description = page.Description,
        Url = "/" + page.Path.Trim('/') + "/"
    };

    private static HeadlessPlotSummary ToSummary(PlotEntry plot) => new()
    {
        Slug = plot.Slug,
        Title = plot.Title,
        Subtitle = plot.Subtitle,
        Text = plot.Text,
        ImageUrl = plot.ImageUrl,
        Url = $"/plots/{plot.Slug}/",
        Pubdate = plot.Pubdate,
        PartnerName = plot.PartnerName,
        MaterialCount = plot.Materials.Count
    };
}
