using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class MobileNavigationViewModel
{
    public List<MobileNavigationItemViewModel> Items { get; set; } = new();
}
