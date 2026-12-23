using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public class CarouselViewModel
{
    public string Title { get; set; }
    public string TitleUrl { get; set; }
    public string SectionCssClass { get; set; }
    public bool HasNoTabsTitleClass { get; set; }
    public List<CarouselTabViewModel> Tabs { get; set; } = new();
}
