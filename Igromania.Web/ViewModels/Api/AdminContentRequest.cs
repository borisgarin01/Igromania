using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Api;

public sealed class AdminContentRequest
{
    public string Title { get; set; }
    public string Text { get; set; }
    public string Description { get; set; }
    public string Localization { get; set; }
    public int? ArticleCategoryId { get; set; }
    public List<string> Tags { get; set; }
    public List<int> Genres { get; set; }
    public List<int> Developers { get; set; }
    public List<int> Publishers { get; set; }
    public List<int> Platforms { get; set; }
}
