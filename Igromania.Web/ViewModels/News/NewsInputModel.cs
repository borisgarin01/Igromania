using System.Collections.Generic;

namespace Igromania.Web.ViewModels.News;

public class NewsInputModel
{
    public string Title { get; set; }
    public string MaterialId { get; set; }
    public string NewsSlug { get; set; }
    public string NewsDate { get; set; }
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
    public List<NewsRelatedLinkViewModel> Related { get; set; } = new();
    public string RelatedAllUrl { get; set; }

    public static NewsInputModel FromViewModel(NewsViewModel model) => new()
    {
        Title = model.Title,
        MaterialId = model.MaterialId,
        NewsSlug = model.NewsSlug,
        NewsDate = model.NewsDate,
        Category = model.Category,
        CategoryUrl = model.CategoryUrl,
        Author = model.Author,
        AuthorUrl = model.AuthorUrl,
        Tags = new List<string>(model.Tags),
        Description = model.Description,
        CoverImageUrl = model.CoverImageUrl,
        CoverImageAlt = model.CoverImageAlt,
        CoverCaption = model.CoverCaption,
        BodyHtml = model.BodyHtml,
        Related = new List<NewsRelatedLinkViewModel>(model.Related),
        RelatedAllUrl = model.RelatedAllUrl
    };
}
