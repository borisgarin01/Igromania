namespace Igromania.Web.ViewModels.Home;

public sealed class CardImageViewModel
{
    public string Url { get; set; }
    public string ImageUrl { get; set; }
    public string Alt { get; set; }
    public string LinkClass { get; set; }
    public string LinkStyle { get; set; }
    public string FigureClass { get; set; }
    public string Loading { get; set; } = "lazy";
}
