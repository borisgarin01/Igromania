namespace Igromania.Web.Cms;

public static class ContentTypeAliases
{
    public static string Normalize(string value) => value?.ToLowerInvariant() switch
    {
        "article" or "articles" => "article",
        "new" or "news" => "new",
        "review" or "reviews" => "review",
        "video" or "videos" => "video",
        "game" or "games" => "game",
        "genre" or "genres" => "genre",
        "developer" or "developers" => "developer",
        "publisher" or "publishers" => "publisher",
        "platform" or "platforms" => "platform",
        "category" or "categories" or "articlecategory" => "articleCategory",
        _ => null
    };
}
