using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class TopsViewModel
{
    public List<TopSectionViewModel> Sections { get; set; } = new();
}
