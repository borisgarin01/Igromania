using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Review;

public class ReviewInputModel
{
    public string Title { get; set; }
    public string MaterialId { get; set; }
    public string ReviewSlug { get; set; }
    public string ReviewDate { get; set; }
    public string Author { get; set; }
    public string AuthorUrl { get; set; }
    public List<string> Tags { get; set; } = new();
    public string GameTitle { get; set; }
    public string GameCoverUrl { get; set; }
    public string GameCoverAlt { get; set; }
    public string CoverImageUrl { get; set; }
    public string CoverImageAlt { get; set; }
    public string CoverCaption { get; set; }
    public string Rating { get; set; }
    public string RatingColor { get; set; }
    public string UserRating { get; set; }
    public string UserRatingColor { get; set; }
    public string BodyHtml { get; set; }
    public string Verdict { get; set; }
    public List<string> Pros { get; set; } = new();
    public List<string> Cons { get; set; } = new();
    public List<string> HowWePlayed { get; set; } = new();
    public string Localization { get; set; }
    public List<ReviewRelatedLinkViewModel> Related { get; set; } = new();
    public string RelatedAllUrl { get; set; }

    public static ReviewInputModel FromViewModel(ReviewViewModel model) => new()
    {
        Title = model.Title,
        MaterialId = model.MaterialId,
        ReviewSlug = model.ReviewSlug,
        ReviewDate = model.ReviewDate,
        Author = model.Author,
        AuthorUrl = model.AuthorUrl,
        Tags = new List<string>(model.Tags),
        GameTitle = model.GameTitle,
        GameCoverUrl = model.GameCoverUrl,
        GameCoverAlt = model.GameCoverAlt,
        CoverImageUrl = model.CoverImageUrl,
        CoverImageAlt = model.CoverImageAlt,
        CoverCaption = model.CoverCaption,
        Rating = model.Rating,
        RatingColor = model.RatingColor,
        UserRating = model.UserRating,
        UserRatingColor = model.UserRatingColor,
        BodyHtml = model.BodyHtml,
        Verdict = model.Verdict,
        Pros = new List<string>(model.Pros),
        Cons = new List<string>(model.Cons),
        HowWePlayed = new List<string>(model.HowWePlayed),
        Localization = model.Localization,
        Related = new List<ReviewRelatedLinkViewModel>(model.Related),
        RelatedAllUrl = model.RelatedAllUrl
    };
}
