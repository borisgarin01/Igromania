using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Igromania.Web.ViewModels.Review;
using Umbraco.Cms.Core.Models;
using Umbraco.Extensions;

namespace Igromania.Web.Cms;

public static class ReviewContentWriter
{
    public static void Apply(IContent content, ReviewInputModel input)
    {
        string title = input.Title?.Trim() ?? string.Empty;
        content.Name = title;

        void Set(string alias, string value) => content.SetValue(alias, value ?? string.Empty);
        void SetLines(string alias, IEnumerable<string> values) =>
            Set(alias, string.Join("\n", values ?? Enumerable.Empty<string>()));

        Set(ReviewContentAliases.Title, title);
        Set(ReviewContentAliases.Text, title);
        Set(ReviewContentAliases.MaterialId, input.MaterialId?.Trim());
        Set(ReviewContentAliases.ReviewSlug, input.ReviewSlug?.Trim());
        Set(ReviewContentAliases.ReviewDate, input.ReviewDate);
        Set(ReviewContentAliases.Author, input.Author);
        Set(ReviewContentAliases.AuthorUrl, input.AuthorUrl);
        Set(ReviewContentAliases.Tags, JsonSerializer.Serialize(input.Tags ?? new List<string>()));
        Set(ReviewContentAliases.GameTitle, input.GameTitle);
        Set(ReviewContentAliases.GameCoverUrl, input.GameCoverUrl);
        Set(ReviewContentAliases.GameCoverAlt, input.GameCoverAlt);
        Set(ReviewContentAliases.CoverImageUrl, input.CoverImageUrl);
        Set(ReviewContentAliases.CoverImageAlt, input.CoverImageAlt);
        Set(ReviewContentAliases.CoverCaption, input.CoverCaption);
        Set(ReviewContentAliases.Rating, input.Rating);
        Set(ReviewContentAliases.RatingColor, input.RatingColor);
        Set(ReviewContentAliases.UserRating, input.UserRating);
        Set(ReviewContentAliases.UserRatingColor, input.UserRatingColor);
        Set(ReviewContentAliases.Body, input.BodyHtml);
        Set(ReviewContentAliases.Verdict, input.Verdict);
        SetLines(ReviewContentAliases.Pros, input.Pros);
        SetLines(ReviewContentAliases.Cons, input.Cons);
        SetLines(ReviewContentAliases.HowWePlayed, input.HowWePlayed);
        Set(ReviewContentAliases.Localization, input.Localization);
        SetLines(
            ReviewContentAliases.RelatedLinks,
            (input.Related ?? new List<ReviewRelatedLinkViewModel>())
                .Select(link => $"{link.Title}|{link.Url}"));
        Set(ReviewContentAliases.RelatedAllUrl, input.RelatedAllUrl);
    }
}
