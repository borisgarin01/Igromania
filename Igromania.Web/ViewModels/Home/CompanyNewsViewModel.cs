using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class CompanyNewsViewModel : CarouselViewModel
{
    public List<CompanyNewsSlideViewModel> Slides { get; set; } = new();
}
