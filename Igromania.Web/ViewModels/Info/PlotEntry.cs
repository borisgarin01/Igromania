using System.Collections.Generic;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Info;

public sealed class PlotEntry
{
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Pubdate { get; set; } = string.Empty;
    public string PartnerName { get; set; } = string.Empty;
    public string PartnerLink { get; set; } = string.Empty;
    public string PartnerLogo { get; set; } = string.Empty;
    public List<PlotMaterialEntry> Materials { get; set; } = new();
}
