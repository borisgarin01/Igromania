using System.Collections.Generic;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Info;

public sealed class InfoPageEntry
{
    public string Path { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Html { get; set; } = string.Empty;
}

public sealed class InfoPageViewModel
{
    public HeadViewModel Head { get; set; } = new();
    public HeaderViewModel Header { get; set; } = new();
    public SidebarViewModel Sidebar { get; set; } = new();
    public FooterViewModel Footer { get; set; } = new();
    public MobileNavigationViewModel MobileNavigation { get; set; } = new();
    public InfoPageEntry Page { get; set; } = new();
}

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

public sealed class PlotPageViewModel
{
    public HeadViewModel Head { get; set; } = new();
    public HeaderViewModel Header { get; set; } = new();
    public SidebarViewModel Sidebar { get; set; } = new();
    public FooterViewModel Footer { get; set; } = new();
    public MobileNavigationViewModel MobileNavigation { get; set; } = new();
    public PlotEntry Plot { get; set; } = new();
}
