using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Api;

public class ContentItemDto
{
    public int Id { get; set; }
    public Guid Key { get; set; }
    public string Name { get; set; }
    public string Title { get; set; }
    public string ContentType { get; set; }
    public string Url { get; set; }
}

public sealed class ArticleApiDto : ContentItemDto
{
    public string Text { get; set; }
    public string ImageUrl { get; set; }
    public ContentItemDto Category { get; set; }
}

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

public sealed class ContentLinkDto
{
    public string Title { get; set; }
    public string Url { get; set; }
}

public sealed class ReviewApiDto : ContentItemDto
{
    public string Text { get; set; }
}

public sealed class VideoApiDto : ContentItemDto
{
}

public sealed class GameApiDto : ContentItemDto
{
    public string Description { get; set; }
    public string Localization { get; set; }
    public IReadOnlyList<ContentItemDto> Genres { get; set; } = new List<ContentItemDto>();
    public IReadOnlyList<ContentItemDto> Developers { get; set; } = new List<ContentItemDto>();
    public IReadOnlyList<ContentItemDto> Publishers { get; set; } = new List<ContentItemDto>();
    public IReadOnlyList<ContentItemDto> Platforms { get; set; } = new List<ContentItemDto>();
}
