using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Igromania.Web.ViewModels.News;
using Umbraco.Cms.Core.Models;
using Umbraco.Extensions;

namespace Igromania.Web.Cms;

public static class NewsContentWriter
{
    public static void Apply(IContent content, NewsInputModel input)
    {
        string title = input.Title?.Trim() ?? string.Empty;
        content.Name = title;

        void Set(string alias, string value) => content.SetValue(alias, value ?? string.Empty);

        Set(NewsContentAliases.Title, title);
        Set(NewsContentAliases.MaterialId, input.MaterialId?.Trim());
        Set(NewsContentAliases.NewsSlug, input.NewsSlug?.Trim());
        Set(NewsContentAliases.NewsDate, input.NewsDate);
        Set(NewsContentAliases.Category, input.Category);
        Set(NewsContentAliases.CategoryUrl, input.CategoryUrl);
        Set(NewsContentAliases.Author, input.Author);
        Set(NewsContentAliases.AuthorUrl, input.AuthorUrl);
        Set(NewsContentAliases.Tags, JsonSerializer.Serialize(input.Tags ?? new List<string>()));
        Set(NewsContentAliases.Description, input.Description);
        Set(NewsContentAliases.CoverImageUrl, input.CoverImageUrl);
        Set(NewsContentAliases.CoverImageAlt, input.CoverImageAlt);
        Set(NewsContentAliases.CoverCaption, input.CoverCaption);
        Set(NewsContentAliases.Body, input.BodyHtml);
        Set(
            NewsContentAliases.RelatedLinks,
            string.Join("\n", (input.Related ?? new List<NewsRelatedLinkViewModel>()).Select(link => $"{link.Title}|{link.Url}")));
        Set(NewsContentAliases.RelatedAllUrl, input.RelatedAllUrl);
    }
}
