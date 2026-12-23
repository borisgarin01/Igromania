using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class FooterLinkGroupViewModel
{
    public string CssClass { get; set; }
    public string Title { get; set; }
    public string TitleStyle { get; set; }
    public List<FooterLinkViewModel> Links { get; set; } = new();
}
