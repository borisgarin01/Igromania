using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class ReviewsViewModel : CarouselViewModel
{
    public List<NewsCardSlideViewModel> Slides { get; set; } = new();
}
