using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class FooterViewModel
{
    public List<FooterLinkGroupViewModel> Groups { get; set; } = new();
    public string SubscribeTitle { get; set; }
    public string EmailPlaceholder { get; set; }
    public List<string> MiddleTextBlocks { get; set; } = new();
    public string CopyrightStartYear { get; set; }
    public string CopyrightEndYear { get; set; }
    public string CopyrightOwner { get; set; }
    public string AdvertiseText { get; set; }
    public string AdvertiseUrl { get; set; }
    public string AgeLabel { get; set; }
}

public sealed class FooterLinkGroupViewModel
{
    public string CssClass { get; set; }
    public string Title { get; set; }
    public string TitleStyle { get; set; }
    public List<FooterLinkViewModel> Links { get; set; } = new();
}

public sealed class FooterLinkViewModel
{
    public string Text { get; set; }
    public string Url { get; set; }
    public string Target { get; set; }
    public string Prefix { get; set; }
    public bool IsDesktopHidden { get; set; }
}
