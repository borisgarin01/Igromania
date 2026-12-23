using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class VideosViewModel : CarouselViewModel
{
    public List<VideoSlideViewModel> Slides { get; set; } = new();
}
