using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class TopsViewModel
{
    public List<TopSectionViewModel> Sections { get; set; } = new();
}

public sealed class TopSectionViewModel
{
    public string Tag { get; set; }
    public string TagUrl { get; set; }
    public List<TopItemViewModel> Items { get; set; } = new();
    public string FooterText { get; set; }
    public string FooterUrl { get; set; }
}

public sealed class TopItemViewModel
{
    public string Title { get; set; }
    public string Url { get; set; }
}
