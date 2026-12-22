using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Headless;

public sealed class PagedResponse<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
}

public class HeadlessContentSummary
{
    public int Id { get; set; }
    public Guid Key { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public string MaterialId { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public string CoverImageAlt { get; set; } = string.Empty;
    public string CoverCaption { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string CategoryUrl { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string AuthorUrl { get; set; } = string.Empty;
    public int? AuthorId { get; set; }
    public IReadOnlyList<string> Tags { get; set; } = Array.Empty<string>();
    public DateTime UpdatedAt { get; set; }
}

public sealed class HeadlessContentDetail : HeadlessContentSummary
{
    public string BodyHtml { get; set; } = string.Empty;
    public IReadOnlyList<HeadlessLink> Related { get; set; } = Array.Empty<HeadlessLink>();
    public string RelatedAllUrl { get; set; } = string.Empty;

    // Review-specific properties are empty for news and articles.
    public string Rating { get; set; } = string.Empty;
    public string RatingColor { get; set; } = string.Empty;
    public string UserRating { get; set; } = string.Empty;
    public string UserRatingColor { get; set; } = string.Empty;
    public string GameTitle { get; set; } = string.Empty;
    public string GameCoverUrl { get; set; } = string.Empty;
    public string GameCoverAlt { get; set; } = string.Empty;
    public string Verdict { get; set; } = string.Empty;
    public IReadOnlyList<string> Pros { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Cons { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> HowWePlayed { get; set; } = Array.Empty<string>();
    public string Localization { get; set; } = string.Empty;
}

public sealed class HeadlessLink
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public class HeadlessGameSummary
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ReleaseDate { get; set; } = string.Empty;
    public string ReleaseYear { get; set; } = string.Empty;
    public double? Rating { get; set; }
    public IReadOnlyList<string> Genres { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Platforms { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Developers { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Publishers { get; set; } = Array.Empty<string>();
}

public sealed class HeadlessGameDetail : HeadlessGameSummary
{
    public IReadOnlyList<HeadlessGameReview> Reviews { get; set; } = Array.Empty<HeadlessGameReview>();
}

public sealed class HeadlessGameReview
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public double? Rating { get; set; }
}

public class HeadlessInfoPageSummary
{
    public string Slug { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public sealed class HeadlessInfoPageDetail : HeadlessInfoPageSummary
{
    public string Html { get; set; } = string.Empty;
}

public class HeadlessPlotSummary
{
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Pubdate { get; set; } = string.Empty;
    public string PartnerName { get; set; } = string.Empty;
    public int MaterialCount { get; set; }
}

public sealed class HeadlessPlotDetail : HeadlessPlotSummary
{
    public string PartnerLink { get; set; } = string.Empty;
    public string PartnerLogo { get; set; } = string.Empty;
    public IReadOnlyList<HeadlessPlotMaterial> Materials { get; set; } = Array.Empty<HeadlessPlotMaterial>();
}

public sealed class HeadlessPlotMaterial
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
}
