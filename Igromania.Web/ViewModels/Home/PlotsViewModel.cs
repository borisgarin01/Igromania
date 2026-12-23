using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class PlotsViewModel
{
    public string VerticalLabel { get; set; }
    public string Title { get; set; }
    public ImageViewModel Image { get; set; }
    public PartnerViewModel Partner { get; set; }
    public List<PlotLinkViewModel> Links { get; set; } = new();
    public string FooterText { get; set; }
    public string FooterUrl { get; set; }
}
