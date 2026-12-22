using Umbraco.Cms.Core.Models.PublishedContent;

namespace Igromania.Web.Cms;

public static class ContentUrlHelper
{
    public static string GetPath(IPublishedContent content) => content.ContentType.Alias switch
    {
        ReviewContentAliases.ContentType => ReviewUrlHelper.GetPath(content),
        NewsContentAliases.ContentType => NewsUrlHelper.GetPath(content),
        ArticleContentAliases.ContentType => ArticleUrlHelper.GetPath(content),
        _ => content.Url()
    };
}
