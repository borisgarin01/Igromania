using System;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Review;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;

namespace Igromania.Web.Reviews;

public sealed class ReviewContentService : IReviewContentService
{
    private readonly IContentService _contentService;
    private readonly IContentTypeService _contentTypeService;

    public ReviewContentService(IContentService contentService, IContentTypeService contentTypeService)
    {
        _contentService = contentService;
        _contentTypeService = contentTypeService;
    }

    public IContent Create(ReviewInputModel input)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
        {
            throw new InvalidOperationException("Укажите заголовок обзора.");
        }

        IContentType contentType = _contentTypeService.Get(ReviewContentAliases.ContentType)
            ?? throw new InvalidOperationException("Тип контента review не найден.");

        var content = new Content(input.Title.Trim(), Constants.System.Root, contentType);
        ReviewContentWriter.Apply(content, input);

        _contentService.Save(content);
        var publishResult = _contentService.Publish(content, new[] { "*" });
        if (publishResult.Success is false)
        {
            throw new InvalidOperationException($"Обзор сохранён, но публикация не удалась: {publishResult.Result}");
        }

        return content;
    }

    public bool Update(int id, ReviewInputModel input)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
        {
            throw new InvalidOperationException("Укажите заголовок обзора.");
        }

        IContent content = _contentService.GetById(id);
        if (content is null || content.ContentType.Alias != ReviewContentAliases.ContentType)
        {
            return false;
        }

        ReviewContentWriter.Apply(content, input);
        _contentService.Save(content);
        var publishResult = _contentService.Publish(content, new[] { "*" });
        if (publishResult.Success is false)
        {
            throw new InvalidOperationException($"Обзор сохранён, но публикация не удалась: {publishResult.Result}");
        }

        return true;
    }

    public bool Delete(int id)
    {
        IContent content = _contentService.GetById(id);
        if (content is null || content.ContentType.Alias != ReviewContentAliases.ContentType)
        {
            return false;
        }

        _contentService.Delete(content);
        return true;
    }
}
