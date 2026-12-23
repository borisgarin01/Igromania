using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class FooterLinkViewModel
{
    public string Text { get; set; }
    public string Url { get; set; }
    public string Target { get; set; }
    public string Prefix { get; set; }
    public bool IsDesktopHidden { get; set; }
}
