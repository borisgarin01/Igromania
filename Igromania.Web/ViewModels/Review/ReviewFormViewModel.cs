using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Igromania.Web.ViewModels.Review;

public sealed class ReviewFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите заголовок обзора.")]
    [Display(Name = "Заголовок")]
    public string Title { get; set; }

    [Display(Name = "Material ID (часть URL /review/{id}/...)")]
    public string MaterialId { get; set; }

    [Display(Name = "Slug (часть URL /review/{id}/{slug}/)")]
    public string ReviewSlug { get; set; }

    [Display(Name = "Дата обзора")]
    public string ReviewDate { get; set; }

    [Display(Name = "Автор")]
    public string Author { get; set; }

    [Display(Name = "Ссылка на автора")]
    public string AuthorUrl { get; set; }

    [Display(Name = "Теги (по одному в строке)")]
    public string Tags { get; set; }

    [Display(Name = "Игра")]
    public string GameTitle { get; set; }

    [Display(Name = "Обложка игры (URL)")]
    public string GameCoverUrl { get; set; }

    [Display(Name = "Alt обложки игры")]
    public string GameCoverAlt { get; set; }

    [Display(Name = "Главная обложка (URL)")]
    public string CoverImageUrl { get; set; }

    [Display(Name = "Alt главной обложки")]
    public string CoverImageAlt { get; set; }

    [Display(Name = "Подпись обложки")]
    public string CoverCaption { get; set; }

    [Display(Name = "Оценка Игромании")]
    public string Rating { get; set; }

    [Display(Name = "Цвет оценки Игромании")]
    public string RatingColor { get; set; }

    [Display(Name = "Оценка пользователей")]
    public string UserRating { get; set; }

    [Display(Name = "Цвет оценки пользователей")]
    public string UserRatingColor { get; set; }

    [Display(Name = "Текст обзора (HTML)")]
    public string BodyHtml { get; set; }

    [Display(Name = "Вердикт")]
    public string Verdict { get; set; }

    [Display(Name = "Достоинства (по одному в строке)")]
    public string Pros { get; set; }

    [Display(Name = "Недостатки (по одному в строке)")]
    public string Cons { get; set; }

    [Display(Name = "Как мы играли (по одному в строке)")]
    public string HowWePlayed { get; set; }

    [Display(Name = "Локализация")]
    public string Localization { get; set; }

    [Display(Name = "Связанные материалы (Название|URL по одному в строке)")]
    public string RelatedLinks { get; set; }

    [Display(Name = "Ссылка «Читать ещё»")]
    public string RelatedAllUrl { get; set; }

    public static ReviewFormViewModel FromReview(ReviewViewModel model) => new()
    {
        Id = model.ContentId,
        Title = model.Title,
        MaterialId = model.MaterialId,
        ReviewSlug = model.ReviewSlug,
        ReviewDate = model.ReviewDate,
        Author = model.Author,
        AuthorUrl = model.AuthorUrl,
        Tags = string.Join("\n", model.Tags),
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
        Pros = string.Join("\n", model.Pros),
        Cons = string.Join("\n", model.Cons),
        HowWePlayed = string.Join("\n", model.HowWePlayed),
        Localization = model.Localization,
        RelatedLinks = string.Join("\n", model.Related.Select(link => $"{link.Title}|{link.Url}")),
        RelatedAllUrl = model.RelatedAllUrl
    };

    public ReviewInputModel ToInput() => new()
    {
        Title = Title?.Trim(),
        MaterialId = MaterialId?.Trim(),
        ReviewSlug = ReviewSlug?.Trim(),
        ReviewDate = ReviewDate,
        Author = Author,
        AuthorUrl = AuthorUrl,
        Tags = Lines(Tags),
        GameTitle = GameTitle,
        GameCoverUrl = GameCoverUrl,
        GameCoverAlt = GameCoverAlt,
        CoverImageUrl = CoverImageUrl,
        CoverImageAlt = CoverImageAlt,
        CoverCaption = CoverCaption,
        Rating = Rating,
        RatingColor = RatingColor,
        UserRating = UserRating,
        UserRatingColor = UserRatingColor,
        BodyHtml = BodyHtml,
        Verdict = Verdict,
        Pros = Lines(Pros),
        Cons = Lines(Cons),
        HowWePlayed = Lines(HowWePlayed),
        Localization = Localization,
        Related = ParseRelated(RelatedLinks),
        RelatedAllUrl = RelatedAllUrl
    };

    private static List<string> Lines(string value) =>
        (value ?? string.Empty)
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();

    private static List<ReviewRelatedLinkViewModel> ParseRelated(string value)
    {
        var result = new List<ReviewRelatedLinkViewModel>();
        foreach (string line in Lines(value))
        {
            string[] parts = line.Split('|', 2, StringSplitOptions.TrimEntries);
            if (parts.Length == 2 && parts[0].Length > 0 && parts[1].Length > 0)
            {
                result.Add(new ReviewRelatedLinkViewModel { Title = parts[0], Url = parts[1] });
            }
        }

        return result;
    }
}
