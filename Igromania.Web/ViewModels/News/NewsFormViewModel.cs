using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Igromania.Web.ViewModels.News;

public sealed class NewsFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите заголовок новости.")]
    [Display(Name = "Заголовок")]
    public string Title { get; set; }

    [Display(Name = "Material ID (часть URL /news/{id}/...)")]
    public string MaterialId { get; set; }

    [Display(Name = "Slug (часть URL /news/{id}/{slug}/)")]
    public string NewsSlug { get; set; }

    [Display(Name = "Дата новости")]
    public string NewsDate { get; set; }

    [Display(Name = "Категория")]
    public string Category { get; set; }

    [Display(Name = "Ссылка категории")]
    public string CategoryUrl { get; set; }

    [Display(Name = "Автор")]
    public string Author { get; set; }

    [Display(Name = "Ссылка на автора")]
    public string AuthorUrl { get; set; }

    [Display(Name = "Теги (по одному в строке)")]
    public string Tags { get; set; }

    [Display(Name = "Описание")]
    public string Description { get; set; }

    [Display(Name = "Обложка (URL)")]
    public string CoverImageUrl { get; set; }

    [Display(Name = "Alt обложки")]
    public string CoverImageAlt { get; set; }

    [Display(Name = "Подпись обложки")]
    public string CoverCaption { get; set; }

    [Display(Name = "Текст новости (HTML)")]
    public string BodyHtml { get; set; }

    [Display(Name = "Связанные материалы (Название|URL по одному в строке)")]
    public string RelatedLinks { get; set; }

    [Display(Name = "Ссылка «Читать ещё»")]
    public string RelatedAllUrl { get; set; }

    public static NewsFormViewModel FromNews(NewsViewModel model) => new()
    {
        Id = model.ContentId,
        Title = model.Title,
        MaterialId = model.MaterialId,
        NewsSlug = model.NewsSlug,
        NewsDate = model.NewsDate,
        Category = model.Category,
        CategoryUrl = model.CategoryUrl,
        Author = model.Author,
        AuthorUrl = model.AuthorUrl,
        Tags = string.Join("\n", model.Tags),
        Description = model.Description,
        CoverImageUrl = model.CoverImageUrl,
        CoverImageAlt = model.CoverImageAlt,
        CoverCaption = model.CoverCaption,
        BodyHtml = model.BodyHtml,
        RelatedLinks = string.Join("\n", model.Related.Select(link => $"{link.Title}|{link.Url}")),
        RelatedAllUrl = model.RelatedAllUrl
    };

    public NewsInputModel ToInput() => new()
    {
        Title = Title?.Trim(),
        MaterialId = MaterialId?.Trim(),
        NewsSlug = NewsSlug?.Trim(),
        NewsDate = NewsDate,
        Category = Category,
        CategoryUrl = CategoryUrl,
        Author = Author,
        AuthorUrl = AuthorUrl,
        Tags = Lines(Tags),
        Description = Description,
        CoverImageUrl = CoverImageUrl,
        CoverImageAlt = CoverImageAlt,
        CoverCaption = CoverCaption,
        BodyHtml = BodyHtml,
        Related = ParseRelated(RelatedLinks),
        RelatedAllUrl = RelatedAllUrl
    };

    private static List<string> Lines(string value) =>
        (value ?? string.Empty)
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();

    private static List<NewsRelatedLinkViewModel> ParseRelated(string value)
    {
        var result = new List<NewsRelatedLinkViewModel>();
        foreach (string line in Lines(value))
        {
            string[] parts = line.Split('|', 2, StringSplitOptions.TrimEntries);
            if (parts.Length == 2 && parts[0].Length > 0 && parts[1].Length > 0)
            {
                result.Add(new NewsRelatedLinkViewModel { Title = parts[0], Url = parts[1] });
            }
        }

        return result;
    }
}
