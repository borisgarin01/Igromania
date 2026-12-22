namespace Igromania.Web.ViewModels.Home;

public sealed class MainViewModel
{
    public int ContentId { get; set; }
    public TopBannerViewModel TopBanner { get; set; } = new();
    public TopStoriesViewModel TopStories { get; set; } = new();
    public CompanyNewsViewModel CompanyNews { get; set; } = new();
    public PlotsViewModel Plots { get; set; } = new();
    public ReviewsViewModel Reviews { get; set; } = new();
    public ArticlesViewModel Articles { get; set; } = new();
    public VideosViewModel Videos { get; set; } = new();
    public TopsViewModel Tops { get; set; } = new();
}
