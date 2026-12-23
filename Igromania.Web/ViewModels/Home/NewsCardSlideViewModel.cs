using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public sealed class NewsCardSlideViewModel
{
    public string Url { get; set; }
    public ImageViewModel Image { get; set; }
    public string Title { get; set; }
    public string Rating { get; set; }
    public string RatingBackgroundColor { get; set; }
    public CategoryViewModel Category { get; set; }
}
