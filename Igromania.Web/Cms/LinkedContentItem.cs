using System.Collections.Generic;

namespace Igromania.Web.Cms;

public sealed class LinkedContentItem
{
    public string ContentType { get; set; }
    public string Title { get; set; }
    public string MaterialId { get; set; }
    public string Slug { get; set; }
    public string Date { get; set; }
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
    public List<LinkedContentLink> Related { get; set; } = new();
    public string RelatedAllUrl { get; set; }
    public string Url { get; set; }

    public string Rating { get; set; }
    public string RatingColor { get; set; }
    public string UserRating { get; set; }
    public string UserRatingColor { get; set; }
    public string GameTitle { get; set; }
    public string GameCoverUrl { get; set; }
    public string GameCoverAlt { get; set; }
    public string Verdict { get; set; }
    public List<string> Pros { get; set; } = new();
    public List<string> Cons { get; set; } = new();
    public List<string> HowWePlayed { get; set; } = new();
    public string Localization { get; set; }
}

public sealed class LinkedContentLink
{
    public string Title { get; set; }
    public string Url { get; set; }
}
