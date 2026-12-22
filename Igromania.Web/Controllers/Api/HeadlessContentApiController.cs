using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Igromania.Web.Headless;
using Igromania.Web.ViewModels.Headless;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/headless/v1")]
public sealed class HeadlessContentApiController : ControllerBase
{
    private readonly HeadlessContentService _service;

    public HeadlessContentApiController(HeadlessContentService service)
    {
        _service = service;
    }

    [HttpGet("{resource}")]
    public ActionResult<PagedResponse<HeadlessContentSummary>> GetList(
        string resource,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = HeadlessPaging.DefaultPageSize,
        [FromQuery] string q = null,
        [FromQuery] string category = null,
        [FromQuery] string tag = null,
        [FromQuery] int? authorId = null,
        [FromQuery] string sort = "date_desc")
    {
        string alias = HeadlessContentService.GetAliasForResource(resource);
        if (alias is null)
        {
            return NotFound(new { message = $"Неизвестный тип контента '{resource}'. Доступны: news, reviews, articles." });
        }

        if (HeadlessPaging.IsValid(page, pageSize) is false)
        {
            return BadRequest(new { message = "page должен быть >= 1, pageSize — от 1 до 100." });
        }

        IEnumerable<IPublishedContent> query = _service.All(alias);
        if (string.IsNullOrWhiteSpace(q) is false)
        {
            string search = q.Trim();
            query = query.Where(content =>
                Contains(content.Value<string>("title") ?? content.Name, search)
                || Contains(content.Value<string>("description"), search)
                || Contains(content.Value<string>("author"), search)
                || (content.Value<IEnumerable<string>>("tags") ?? Enumerable.Empty<string>())
                    .Any(value => Contains(value, search)));
        }

        if (string.IsNullOrWhiteSpace(category) is false)
        {
            string value = category.Trim().Trim('/');
            query = query.Where(content =>
                string.Equals(content.Value<string>("category")?.Trim(), value, StringComparison.OrdinalIgnoreCase)
                || string.Equals(
                    content.Value<string>("categoryUrl")?.Trim('/'),
                    value,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (string.IsNullOrWhiteSpace(tag) is false)
        {
            string value = tag.Trim().TrimStart('#');
            query = query.Where(content =>
                (content.Value<IEnumerable<string>>("tags") ?? Enumerable.Empty<string>())
                .Any(item => string.Equals(item?.Trim(), value, StringComparison.OrdinalIgnoreCase)));
        }

        if (authorId.HasValue)
        {
            query = query.Where(content => _service.ToSummary(content).AuthorId == authorId.Value);
        }

        IEnumerable<IPublishedContent> ordered;
        switch ((sort ?? "date_desc").Trim().ToLowerInvariant())
        {
            case "date_desc":
                ordered = query.OrderByDescending(HeadlessContentService.GetSortDate).ThenByDescending(content => content.Id);
                break;
            case "date_asc":
                ordered = query.OrderBy(HeadlessContentService.GetSortDate).ThenBy(content => content.Id);
                break;
            case "title_asc":
                ordered = query.OrderBy(
                    content => content.Value<string>("title") ?? content.Name,
                    StringComparer.OrdinalIgnoreCase);
                break;
            case "title_desc":
                ordered = query.OrderByDescending(
                    content => content.Value<string>("title") ?? content.Name,
                    StringComparer.OrdinalIgnoreCase);
                break;
            default:
                return BadRequest(new { message = "Неизвестный sort. Доступны: date_desc, date_asc, title_asc, title_desc." });
        }

        List<IPublishedContent> all = ordered.ToList();
        List<HeadlessContentSummary> items = all
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(_service.ToSummary)
            .ToList();
        Response.Headers["X-Total-Count"] = all.Count.ToString(CultureInfo.InvariantCulture);
        return Ok(HeadlessPaging.Create(items, page, pageSize, all.Count));
    }

    [HttpGet("{resource}/{id:int}")]
    public ActionResult<HeadlessContentDetail> Get(string resource, int id)
    {
        string alias = HeadlessContentService.GetAliasForResource(resource);
        if (alias is null)
        {
            return NotFound(new { message = $"Неизвестный тип контента '{resource}'." });
        }

        IPublishedContent content = FindByMaterialId(alias, id);
        return content is null ? NotFound() : Ok(_service.ToDetail(content));
    }

    [HttpGet("{resource}/slug/{slug}")]
    public ActionResult<HeadlessContentDetail> GetBySlug(string resource, string slug)
    {
        string alias = HeadlessContentService.GetAliasForResource(resource);
        if (alias is null)
        {
            return NotFound(new { message = $"Неизвестный тип контента '{resource}'." });
        }

        string slugField = alias switch
        {
            HeadlessContentService.NewsAlias => "newsSlug",
            HeadlessContentService.ReviewAlias => "reviewSlug",
            _ => "articleSlug"
        };
        IPublishedContent content = _service.All(alias).FirstOrDefault(item =>
            string.Equals(item.Value<string>(slugField)?.Trim(), slug?.Trim(), StringComparison.OrdinalIgnoreCase));
        return content is null ? NotFound() : Ok(_service.ToDetail(content));
    }

    private IPublishedContent FindByMaterialId(string alias, int id)
    {
        IReadOnlyList<IPublishedContent> all = _service.All(alias);
        string materialId = id.ToString(CultureInfo.InvariantCulture);
        return all.FirstOrDefault(content => string.Equals(content.Value<string>("materialId"), materialId, StringComparison.Ordinal))
            ?? all.FirstOrDefault(content => content.Id == id);
    }

    private static bool Contains(string value, string search) =>
        string.IsNullOrEmpty(value) is false && value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
}
