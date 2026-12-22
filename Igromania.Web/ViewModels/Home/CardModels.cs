namespace Igromania.Web.ViewModels.Home;

public sealed class ImageViewModel
{
    public string Url { get; set; }
    public string Alt { get; set; }
    public string Title { get; set; }
}

public sealed class CategoryViewModel
{
    public string Text { get; set; }
    public string Url { get; set; }
    public bool IsMania { get; set; }
}
