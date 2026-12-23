using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class VideoSlideViewModel
{
    public string Url { get; set; }
    public ImageViewModel Image { get; set; }
    public string Title { get; set; }
    public CategoryViewModel Category { get; set; }
    public string SlideCssClass { get; set; }
}
