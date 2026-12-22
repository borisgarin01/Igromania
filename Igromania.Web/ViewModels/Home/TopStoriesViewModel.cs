using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Home;

public enum TopStoryCellKind
{
    Hero,
    MoreNews,
    Advertise,
    ImageCard,
    TextCard
}

public sealed class TopStoriesViewModel
{
    public List<TopStoryCellViewModel> Cells { get; set; } = new();
}

public sealed class TopStoryCellViewModel
{
    public TopStoryCellKind Kind { get; set; }
    public string Url { get; set; }
    public string Title { get; set; }
    public string Excerpt { get; set; }
    public ImageViewModel Image { get; set; }
    public CategoryViewModel Category { get; set; }
    public string AgeLabel { get; set; }
    public string ActionText { get; set; }
    public string ActionUrl { get; set; }
}
