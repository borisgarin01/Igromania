using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Api;

public sealed class NewsApiDto : ContentItemDto
{
    public string MaterialId { get; set; }
    public string NewsSlug { get; set; }
    public string NewsDate { get; set; }
    public string Category { get; set; }
    public string CategoryUrl { get; set; }
    public string Author { get; set; }
    public string AuthorUrl { get; set; }
    public string Description { get; set; }
    public IReadOnlyList<string> Tags { get; set; } = new List<string>();
    public string CoverImageUrl { get; set; }
    public string CoverImageAlt { get; set; }
    public string CoverCaption { get; set; }
    public string BodyHtml { get; set; }
    public IReadOnlyList<ContentLinkDto> RelatedLinks { get; set; } = new List<ContentLinkDto>();
    public string RelatedAllUrl { get; set; }
}
