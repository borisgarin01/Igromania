using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class TopStoriesViewModel
{
    public List<TopStoryCellViewModel> Cells { get; set; } = new();
}
