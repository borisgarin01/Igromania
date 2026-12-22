using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class MobileNavigationViewModel
{
    public List<MobileNavigationItemViewModel> Items { get; set; } = new();
}

public sealed class MobileNavigationItemViewModel
{
    public string Text { get; set; }
    public string Url { get; set; }
    public bool IsActive { get; set; }
    public bool HasChevron { get; set; }
    public List<MobileNavigationChildViewModel> Children { get; set; } = new();
}

public sealed class MobileNavigationChildViewModel
{
    public string Text { get; set; }
    public string Url { get; set; }
}
