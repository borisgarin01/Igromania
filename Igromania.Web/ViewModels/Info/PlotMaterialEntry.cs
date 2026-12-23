using System.Collections.Generic;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Info;

public sealed class PlotMaterialEntry
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
}
