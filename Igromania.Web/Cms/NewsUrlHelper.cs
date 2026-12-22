using System;
using System.Globalization;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Igromania.Web.Cms;

public static class NewsUrlHelper
{
    public static string GetMaterialId(IPublishedContent content) =>
        content.Value<string>(NewsContentAliases.MaterialId)?.Trim();

    public static string GetSlug(IPublishedContent content) =>
        content.Value<string>(NewsContentAliases.NewsSlug)?.Trim().Trim('/');

    public static string GetPath(IPublishedContent content)
    {
        string materialId = GetMaterialId(content);
        string slug = GetSlug(content);
        if (int.TryParse(materialId, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)
            && string.IsNullOrWhiteSpace(slug) is false)
        {
            return $"/news/{materialId}/{slug}/";
        }

        return content.Url();
    }
}
