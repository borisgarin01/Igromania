using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class TopSectionViewModel
{
    public string Tag { get; set; }
    public string TagUrl { get; set; }
    public List<TopItemViewModel> Items { get; set; } = new();
    public string FooterText { get; set; }
    public string FooterUrl { get; set; }
}
