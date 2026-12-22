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

public sealed class CarouselTabViewModel
{
    public string Text { get; set; }
    public bool IsActive { get; set; }
}

public sealed class CompanyNewsViewModel : CarouselViewModel
{
    public List<CompanyNewsSlideViewModel> Slides { get; set; } = new();
}

public sealed class CompanyNewsSlideViewModel
{
    public string Url { get; set; }
    public ImageViewModel Image { get; set; }
    public string CompanyName { get; set; }
    public string Title { get; set; }
    public CategoryViewModel Category { get; set; }
}

public sealed class ReviewsViewModel : CarouselViewModel
{
    public List<NewsCardSlideViewModel> Slides { get; set; } = new();
}

public sealed class ArticlesViewModel : CarouselViewModel
{
    public List<NewsCardSlideViewModel> Slides { get; set; } = new();
}

public sealed class NewsCardSlideViewModel
{
    public string Url { get; set; }
    public ImageViewModel Image { get; set; }
    public string Title { get; set; }
    public string Rating { get; set; }
    public string RatingBackgroundColor { get; set; }
    public CategoryViewModel Category { get; set; }
}

public sealed class VideosViewModel : CarouselViewModel
{
    public List<VideoSlideViewModel> Slides { get; set; } = new();
}

public sealed class VideoSlideViewModel
{
    public string Url { get; set; }
    public ImageViewModel Image { get; set; }
    public string Title { get; set; }
    public CategoryViewModel Category { get; set; }
    public string SlideCssClass { get; set; }
}
