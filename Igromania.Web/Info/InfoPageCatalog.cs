using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Igromania.Web.ViewModels.Info;
using Microsoft.AspNetCore.Hosting;

namespace Igromania.Web.Info;

public sealed class InfoPageCatalog
{
    private readonly Dictionary<string, InfoPageEntry> _pages;
    private readonly Dictionary<string, PlotEntry> _plots;

    public InfoPageCatalog(IWebHostEnvironment environment)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        string pagesPath = Path.Combine(environment.ContentRootPath, "App_Data", "info-pages.json");
        string plotsPath = Path.Combine(environment.ContentRootPath, "App_Data", "plots.json");

        List<InfoPageEntry> pages = JsonSerializer.Deserialize<List<InfoPageEntry>>(
            System.IO.File.ReadAllText(pagesPath), options) ?? new List<InfoPageEntry>();
        List<PlotEntry> plots = JsonSerializer.Deserialize<List<PlotEntry>>(
            System.IO.File.ReadAllText(plotsPath), options) ?? new List<PlotEntry>();

        _pages = pages
            .GroupBy(page => Normalize(page.Path))
            .ToDictionary(group => group.Key, group => group.First());
        _plots = plots
            .Where(plot => string.IsNullOrWhiteSpace(plot.Slug) is false)
            .GroupBy(plot => plot.Slug, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);
    }

    public InfoPageEntry Find(string path) =>
        _pages.TryGetValue(Normalize(path), out InfoPageEntry page) ? page : null;

    public PlotEntry FindPlot(string slug) =>
        _plots.TryGetValue(slug ?? string.Empty, out PlotEntry plot) ? plot : null;

    public IReadOnlyList<InfoPageEntry> Pages => _pages.Values.OrderBy(page => page.Path).ToList();

    public IReadOnlyList<PlotEntry> Plots => _plots.Values.OrderBy(plot => plot.Slug).ToList();

    private static string Normalize(string path) => (path ?? string.Empty).Trim('/').ToLowerInvariant();
}
