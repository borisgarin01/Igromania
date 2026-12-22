using System.Collections.Generic;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Article;

public sealed class ArticleViewModel
{
    public int ContentId { get; set; }
    public HeadViewModel Head { get; set; } = new();
    public HeaderViewModel Header { get; set; } = new();
    public SidebarViewModel Sidebar { get; set; } = new();
    public FooterViewModel Footer { get; set; } = new();
    public MobileNavigationViewModel MobileNavigation { get; set; } = new();

    public string Title { get; set; }
    public string MaterialId { get; set; }
    public string ArticleSlug { get; set; }
    public string ArticleDate { get; set; }
    public string Category { get; set; }
    public string CategoryUrl { get; set; }
    public string Author { get; set; }
    public string AuthorUrl { get; set; }
    public List<string> Tags { get; set; } = new();
    public string Description { get; set; }
    public string CoverImageUrl { get; set; }
    public string CoverImageAlt { get; set; }
    public string CoverCaption { get; set; }
    public string BodyHtml { get; set; }
    public List<ArticleRelatedLinkViewModel> Related { get; set; } = new();
    public string RelatedAllUrl { get; set; }
    public string Url { get; set; }
}

public sealed class ArticleRelatedLinkViewModel
{
    public string Title { get; set; }
    public string Url { get; set; }
}
