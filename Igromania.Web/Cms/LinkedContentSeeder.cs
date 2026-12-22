using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Extensions;

namespace Igromania.Web.Cms;

public static class LinkedContentSeeder
{
    public enum ContentKind
    {
        News,
        Review,
        Article
    }

    public static void Seed(
        IContentService contentService,
        IContentTypeService contentTypeService,
        IWebHostEnvironment environment,
        ContentKind kind,
        ILogger logger)
    {
        string contentTypeAlias = kind switch
        {
            ContentKind.News => NewsContentAliases.ContentType,
            ContentKind.Review => ReviewContentAliases.ContentType,
            ContentKind.Article => ArticleContentAliases.ContentType,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        List<LinkedContentItem> items = LoadItems(environment, kind);
        if (items.Count == 0)
        {
            return;
        }

        IContentType contentType = contentTypeService.Get(contentTypeAlias);
        if (contentType is null)
        {
            logger.LogError("Could not find content type '{ContentType}' for linked content import.", contentTypeAlias);
            return;
        }

        List<IContent> existing = contentService.GetRootContent()
            .Where(content => content.ContentType.Alias == contentTypeAlias)
            .ToList();
        var byMaterialId = existing
            .Where(content => string.IsNullOrWhiteSpace(content.GetValue<string>("materialId")) is false)
            .GroupBy(content => content.GetValue<string>("materialId"))
            .ToDictionary(group => group.Key, group => group.First());

        foreach (LinkedContentItem item in items)
        {
            if (string.IsNullOrWhiteSpace(item.Title) || string.IsNullOrWhiteSpace(item.MaterialId))
            {
                continue;
            }

            try
            {
                IContent content = byMaterialId.TryGetValue(item.MaterialId, out IContent existingContent)
                    ? existingContent
                    : existing.FirstOrDefault(candidate =>
                        string.IsNullOrWhiteSpace(candidate.GetValue<string>("materialId"))
                        && candidate.Name == item.Title);
                bool isNew = content is null;
                content ??= new Content(item.Title, Constants.System.Root, contentType);

                switch (kind)
                {
                    case ContentKind.News:
                        ApplyNews(content, item);
                        break;
                    case ContentKind.Review:
                        ApplyReview(content, item);
                        break;
                    case ContentKind.Article:
                        ApplyArticle(content, item);
                        break;
                }

                contentService.Save(content);
                var publishResult = contentService.Publish(content, new[] { "*" });
                if (publishResult.Success is false)
                {
                    logger.LogError(
                        "Could not publish imported content '{Title}' ({MaterialId}): {Status}",
                        item.Title,
                        item.MaterialId,
                        publishResult.Result);
                }
                else if (isNew)
                {
                    logger.LogInformation(
                        "Imported content '{Title}' ({ContentType}, materialId {MaterialId}).",
                        item.Title,
                        contentTypeAlias,
                        item.MaterialId);
                }
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Could not import content '{Title}' ({MaterialId}).",
                    item.Title,
                    item.MaterialId);
            }
        }
    }

    private static List<LinkedContentItem> LoadItems(IWebHostEnvironment environment, ContentKind kind)
    {
        string path = System.IO.Path.Combine(environment.ContentRootPath, "App_Data", "linked-content.json");
        if (System.IO.File.Exists(path) is false)
        {
            return new List<LinkedContentItem>();
        }

        List<LinkedContentItem> items = JsonSerializer.Deserialize<List<LinkedContentItem>>(
            System.IO.File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? new List<LinkedContentItem>();
        string contentType = kind switch
        {
            ContentKind.News => "news",
            ContentKind.Review => "review",
            ContentKind.Article => "article",
            _ => string.Empty
        };
        return items.Where(item => string.Equals(item.ContentType, contentType, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private static void ApplyNews(IContent content, LinkedContentItem item)
    {
        content.Name = item.Title;
        content.SetValue(NewsContentAliases.Title, item.Title);
        content.SetValue(NewsContentAliases.MaterialId, item.MaterialId);
        content.SetValue(NewsContentAliases.NewsSlug, item.Slug);
        content.SetValue(NewsContentAliases.NewsDate, item.Date);
        content.SetValue(NewsContentAliases.Category, item.Category);
        content.SetValue(NewsContentAliases.CategoryUrl, item.CategoryUrl);
        content.SetValue(NewsContentAliases.Author, item.Author);
        content.SetValue(NewsContentAliases.AuthorUrl, item.AuthorUrl);
        content.SetValue(NewsContentAliases.Tags, JsonSerializer.Serialize(item.Tags));
        content.SetValue(NewsContentAliases.Description, item.Description);
        content.SetValue(NewsContentAliases.CoverImageUrl, item.CoverImageUrl);
        content.SetValue(NewsContentAliases.CoverImageAlt, item.CoverImageAlt);
        content.SetValue(NewsContentAliases.CoverCaption, item.CoverCaption);
        content.SetValue(NewsContentAliases.Body, item.BodyHtml);
        content.SetValue(NewsContentAliases.RelatedLinks, RelatedLines(item));
        content.SetValue(NewsContentAliases.RelatedAllUrl, item.RelatedAllUrl);
    }

    private static void ApplyArticle(IContent content, LinkedContentItem item)
    {
        content.Name = item.Title;
        content.SetValue(ArticleContentAliases.Title, item.Title);
        content.SetValue(
            ArticleContentAliases.Text,
            string.IsNullOrWhiteSpace(item.Description) ? item.Title : item.Description);
        content.SetValue(ArticleContentAliases.MaterialId, item.MaterialId);
        content.SetValue(ArticleContentAliases.ArticleSlug, item.Slug);
        content.SetValue(ArticleContentAliases.ArticleDate, item.Date);
        content.SetValue(ArticleContentAliases.Category, item.Category);
        content.SetValue(ArticleContentAliases.CategoryUrl, item.CategoryUrl);
        content.SetValue(ArticleContentAliases.Author, item.Author);
        content.SetValue(ArticleContentAliases.AuthorUrl, item.AuthorUrl);
        content.SetValue(ArticleContentAliases.Tags, JsonSerializer.Serialize(item.Tags));
        content.SetValue(ArticleContentAliases.Description, item.Description);
        content.SetValue(ArticleContentAliases.CoverImageUrl, item.CoverImageUrl);
        content.SetValue(ArticleContentAliases.CoverImageAlt, item.CoverImageAlt);
        content.SetValue(ArticleContentAliases.CoverCaption, item.CoverCaption);
        content.SetValue(ArticleContentAliases.Body, item.BodyHtml);
        content.SetValue(ArticleContentAliases.RelatedLinks, RelatedLines(item));
        content.SetValue(ArticleContentAliases.RelatedAllUrl, item.RelatedAllUrl);
    }

    private static void ApplyReview(IContent content, LinkedContentItem item)
    {
        content.Name = item.Title;
        content.SetValue(ReviewContentAliases.Title, item.Title);
        content.SetValue(ReviewContentAliases.Text, item.Title);
        content.SetValue(ReviewContentAliases.MaterialId, item.MaterialId);
        content.SetValue(ReviewContentAliases.ReviewSlug, item.Slug);
        content.SetValue(ReviewContentAliases.ReviewDate, item.Date);
        content.SetValue(ReviewContentAliases.Author, item.Author);
        content.SetValue(ReviewContentAliases.AuthorUrl, item.AuthorUrl);
        content.SetValue(ReviewContentAliases.Tags, JsonSerializer.Serialize(item.Tags));
        content.SetValue(ReviewContentAliases.GameTitle, item.GameTitle);
        content.SetValue(ReviewContentAliases.GameCoverUrl, item.GameCoverUrl);
        content.SetValue(ReviewContentAliases.GameCoverAlt, item.GameCoverAlt);
        content.SetValue(ReviewContentAliases.CoverImageUrl, item.CoverImageUrl);
        content.SetValue(ReviewContentAliases.CoverImageAlt, item.CoverImageAlt);
        content.SetValue(ReviewContentAliases.CoverCaption, item.CoverCaption);
        content.SetValue(ReviewContentAliases.Rating, item.Rating);
        content.SetValue(ReviewContentAliases.RatingColor, item.RatingColor);
        content.SetValue(ReviewContentAliases.UserRating, item.UserRating);
        content.SetValue(ReviewContentAliases.UserRatingColor, item.UserRatingColor);
        content.SetValue(ReviewContentAliases.Body, item.BodyHtml);
        content.SetValue(ReviewContentAliases.Verdict, item.Verdict);
        content.SetValue(ReviewContentAliases.Pros, string.Join("\n", item.Pros ?? new List<string>()));
        content.SetValue(ReviewContentAliases.Cons, string.Join("\n", item.Cons ?? new List<string>()));
        content.SetValue(ReviewContentAliases.HowWePlayed, string.Join("\n", item.HowWePlayed ?? new List<string>()));
        content.SetValue(ReviewContentAliases.Localization, item.Localization);
        content.SetValue(ReviewContentAliases.RelatedLinks, RelatedLines(item));
        content.SetValue(ReviewContentAliases.RelatedAllUrl, item.RelatedAllUrl);
    }

    private static string RelatedLines(LinkedContentItem item) =>
        string.Join("\n", (item.Related ?? new List<LinkedContentLink>()).Select(link => $"{link.Title}|{link.Url}"));
}
