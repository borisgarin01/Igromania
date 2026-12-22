using System;
using System.Collections.Generic;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Api;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/content")]
public sealed class ContentApiController : ControllerBase
{
    private readonly IPublishedContentQuery _contentQuery;

    public ContentApiController(IPublishedContentQuery contentQuery)
    {
        _contentQuery = contentQuery;
    }

    [HttpGet("{contentType}")]
    public ActionResult<IReadOnlyList<ContentItemDto>> GetList(string contentType)
    {
        string alias = NormalizeContentType(contentType);
        if (alias is null)
        {
            return NotFound(new { message = $"Неизвестный тип контента '{contentType}'." });
        }

        return Ok(GetAll(alias).Select(ToSummary).ToList());
    }

    [HttpGet("{contentType}/{id:int}")]
    public ActionResult<ContentItemDto> Get(string contentType, int id)
    {
        string alias = NormalizeContentType(contentType);
        if (alias is null)
        {
            return NotFound(new { message = $"Неизвестный тип контента '{contentType}'." });
        }

        IPublishedContent content = _contentQuery.Content(id);
        if (content is null || content.ContentType.Alias != alias)
        {
            return NotFound();
        }

        return Ok(ToDetail(content));
    }

    private IEnumerable<IPublishedContent> GetAll(string alias) =>
        _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .Where(content => content.ContentType.Alias == alias);

    private static string NormalizeContentType(string value) => ContentTypeAliases.Normalize(value);

    private static ContentItemDto ToSummary(IPublishedContent content) => new()
    {
        Id = content.Id,
        Key = content.Key,
        Name = content.Name,
        Title = content.Value<string>("title") ?? content.Name,
        ContentType = content.ContentType.Alias,
        Url = content.Url()
    };

    private static ContentItemDto ToDetail(IPublishedContent content) => content.ContentType.Alias switch
    {
        "article" => new ArticleApiDto
        {
            Id = content.Id,
            Key = content.Key,
            Name = content.Name,
            Title = content.Value<string>("title") ?? content.Name,
            ContentType = content.ContentType.Alias,
            Url = content.Url(),
            Text = content.Value<string>("text"),
            ImageUrl = content.Value<ImageCropperValue>("image")?.Src,
            Category = ToSummary(Single(content, "articleCategory"))
        },
        "new" => new NewsApiDto
        {
            Id = content.Id,
            Key = content.Key,
            Name = content.Name,
            Title = content.Value<string>("title") ?? content.Name,
            ContentType = content.ContentType.Alias,
            Url = content.Url(),
            Description = content.Value<string>("description"),
            Tags = content.Value<IEnumerable<string>>("tags")?.ToList() ?? new List<string>()
        },
        "review" => new ReviewApiDto
        {
            Id = content.Id,
            Key = content.Key,
            Name = content.Name,
            Title = content.Value<string>("title") ?? content.Name,
            ContentType = content.ContentType.Alias,
            Url = content.Url(),
            Text = content.Value<string>("text")
        },
        "video" => new VideoApiDto
        {
            Id = content.Id,
            Key = content.Key,
            Name = content.Name,
            Title = content.Value<string>("title") ?? content.Name,
            ContentType = content.ContentType.Alias,
            Url = content.Url()
        },
        "game" => new GameApiDto
        {
            Id = content.Id,
            Key = content.Key,
            Name = content.Name,
            Title = content.Value<string>("title") ?? content.Name,
            ContentType = content.ContentType.Alias,
            Url = content.Url(),
            Description = content.Value<string>("description"),
            Localization = content.Value<string>("localization"),
            Genres = Many(content, "genres").Select(ToSummary).ToList(),
            Developers = Many(content, "developers").Select(ToSummary).ToList(),
            Publishers = Many(content, "publishers").Select(ToSummary).ToList(),
            Platforms = Many(content, "platforms").Select(ToSummary).ToList()
        },
        _ => ToSummary(content)
    };

    private static IPublishedContent Single(IPublishedContent content, string alias)
    {
        IPublishedContent single = content.Value<IPublishedContent>(alias);
        return single ?? content.Value<IEnumerable<IPublishedContent>>(alias)?.FirstOrDefault();
    }

    private static IEnumerable<IPublishedContent> Many(IPublishedContent content, string alias) =>
        content.Value<IEnumerable<IPublishedContent>>(alias) ?? Enumerable.Empty<IPublishedContent>();
}
