using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Api;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/admin/content")]
public sealed class AdminContentApiController : ControllerBase
{
    private readonly IContentService _contentService;
    private readonly IContentTypeService _contentTypeService;
    private readonly IMemberRoleService _memberRoleService;

    public AdminContentApiController(
        IContentService contentService,
        IContentTypeService contentTypeService,
        IMemberRoleService memberRoleService)
    {
        _contentService = contentService;
        _contentTypeService = contentTypeService;
        _memberRoleService = memberRoleService;
    }

    [HttpPost("{contentType}")]
    public async Task<IActionResult> Create(string contentType, AdminContentRequest request)
    {
        if (await IsAdminAsync() is false)
        {
            return StatusCode(403);
        }

        if (request is null)
        {
            return BadRequest();
        }

        string alias = ContentTypeAliases.Normalize(contentType);
        if (alias is null)
        {
            return NotFound(new { message = $"Неизвестный тип контента '{contentType}'." });
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "Укажите title." });
        }

        IContentType type = _contentTypeService.Get(alias);
        if (type is null)
        {
            return NotFound(new { message = $"Тип контента '{alias}' не найден." });
        }

        var content = new Content(request.Title.Trim(), -1, type);

        try
        {
            Apply(content, alias, request);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }

        _contentService.Save(content);
        if (Publish(content) is false)
        {
            return StatusCode(500, new { message = "Контент сохранён, но публикация не удалась." });
        }

        return Created($"/api/content/{alias}/{content.Id}", ToResult(content));
    }

    [HttpPut("{contentType}/{id:int}")]
    public async Task<IActionResult> Update(string contentType, int id, AdminContentRequest request)
    {
        if (await IsAdminAsync() is false)
        {
            return StatusCode(403);
        }

        if (request is null)
        {
            return BadRequest();
        }

        string alias = ContentTypeAliases.Normalize(contentType);
        if (alias is null)
        {
            return NotFound(new { message = $"Неизвестный тип контента '{contentType}'." });
        }

        IContent content = _contentService.GetById(id);
        if (content is null || content.ContentType.Alias != alias)
        {
            return NotFound();
        }

        try
        {
            Apply(content, alias, request);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }

        _contentService.Save(content);
        if (Publish(content) is false)
        {
            return StatusCode(500, new { message = "Контент сохранён, но публикация не удалась." });
        }

        return Ok(ToResult(content));
    }

    [HttpDelete("{contentType}/{id:int}")]
    public async Task<IActionResult> Delete(string contentType, int id)
    {
        if (await IsAdminAsync() is false)
        {
            return StatusCode(403);
        }

        string alias = ContentTypeAliases.Normalize(contentType);
        if (alias is null)
        {
            return NotFound(new { message = $"Неизвестный тип контента '{contentType}'." });
        }

        IContent content = _contentService.GetById(id);
        if (content is null || content.ContentType.Alias != alias)
        {
            return NotFound();
        }

        _contentService.Delete(content);
        return NoContent();
    }

    private Task<bool> IsAdminAsync() => _memberRoleService.IsCurrentMemberAdminAsync();

    private bool Publish(IContent content)
    {
        var result = _contentService.Publish(content, new[] { "*" });
        return result.Success;
    }

    private void Apply(IContent content, string alias, AdminContentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) is false)
        {
            content.Name = request.Title.Trim();
            content.SetValue("title", request.Title.Trim());
        }

        switch (alias)
        {
            case "article":
                SetIfNotNull(content, "text", request.Text);
                if (request.ArticleCategoryId.HasValue)
                {
                    content.SetValue("articleCategory", ToUdi(request.ArticleCategoryId.Value));
                }
                break;
            case "new":
                SetIfNotNull(content, "description", request.Description);
                if (request.Tags is not null)
                {
                    content.SetValue("tags", JsonSerializer.Serialize(request.Tags));
                }
                break;
            case "review":
                SetIfNotNull(content, "text", request.Text);
                break;
            case "game":
                SetIfNotNull(content, "description", request.Description);
                SetIfNotNull(content, "localization", request.Localization);
                SetMany(content, "genres", request.Genres);
                SetMany(content, "developers", request.Developers);
                SetMany(content, "publishers", request.Publishers);
                SetMany(content, "platforms", request.Platforms);
                break;
        }
    }

    private static void SetIfNotNull(IContent content, string alias, string value)
    {
        if (value is not null)
        {
            content.SetValue(alias, value);
        }
    }

    private void SetMany(IContent content, string alias, IEnumerable<int> ids)
    {
        if (ids is null)
        {
            return;
        }

        content.SetValue(alias, string.Join(",", ids.Select(ToUdi)));
    }

    private string ToUdi(int id)
    {
        IContent related = _contentService.GetById(id)
            ?? throw new InvalidOperationException($"Контент с id {id} не найден.");

        return $"umb://document/{related.Key:N}";
    }

    private static object ToResult(IContent content) => new
    {
        id = content.Id,
        key = content.Key,
        name = content.Name,
        contentType = content.ContentType.Alias
    };
}
