using System;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.News;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;

namespace Igromania.Web.News;

public sealed class NewsContentService : INewsContentService
{
    private readonly IContentService _contentService;
    private readonly IContentTypeService _contentTypeService;

    public NewsContentService(IContentService contentService, IContentTypeService contentTypeService)
    {
        _contentService = contentService;
        _contentTypeService = contentTypeService;
    }

    public IContent Create(NewsInputModel input)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
        {
            throw new InvalidOperationException("Укажите заголовок новости.");
        }

        IContentType contentType = _contentTypeService.Get(NewsContentAliases.ContentType)
            ?? throw new InvalidOperationException("Тип контента new не найден.");

        var content = new Content(input.Title.Trim(), Constants.System.Root, contentType);
        NewsContentWriter.Apply(content, input);

        _contentService.Save(content);
        var publishResult = _contentService.Publish(content, new[] { "*" });
        if (publishResult.Success is false)
        {
            throw new InvalidOperationException($"Новость сохранена, но публикация не удалась: {publishResult.Result}");
        }

        return content;
    }

    public bool Update(int id, NewsInputModel input)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
        {
            throw new InvalidOperationException("Укажите заголовок новости.");
        }

        IContent content = _contentService.GetById(id);
        if (content is null || content.ContentType.Alias != NewsContentAliases.ContentType)
        {
            return false;
        }

        NewsContentWriter.Apply(content, input);
        _contentService.Save(content);
        var publishResult = _contentService.Publish(content, new[] { "*" });
        if (publishResult.Success is false)
        {
            throw new InvalidOperationException($"Новость сохранена, но публикация не удалась: {publishResult.Result}");
        }

        return true;
    }

    public bool Delete(int id)
    {
        IContent content = _contentService.GetById(id);
        if (content is null || content.ContentType.Alias != NewsContentAliases.ContentType)
        {
            return false;
        }

        _contentService.Delete(content);
        return true;
    }
}
