using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Headless;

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
