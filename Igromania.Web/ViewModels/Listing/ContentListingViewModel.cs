using System.Collections.Generic;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Listing;

public sealed class ContentListingViewModel
{
    public HeadViewModel Head { get; set; } = new();
    public HeaderViewModel Header { get; set; } = new();
    public SidebarViewModel Sidebar { get; set; } = new();
    public FooterViewModel Footer { get; set; } = new();
    public MobileNavigationViewModel MobileNavigation { get; set; } = new();
    public string Title { get; set; }
    public IReadOnlyList<ContentListingItemViewModel> Items { get; set; } = new List<ContentListingItemViewModel>();
}

public sealed class ContentListingItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Url { get; set; }
    public string ImageUrl { get; set; }
    public string Category { get; set; }
    public string Date { get; set; }
    public string Author { get; set; }
}
