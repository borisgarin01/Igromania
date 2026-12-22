using System;
using System.Linq;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.News;
using Igromania.Web.ViewModels.News;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Security;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/admin/news")]
public sealed class AdminNewsApiController : ControllerBase
{
    private readonly INewsContentService _newsContentService;
    private readonly IMemberManager _memberManager;
    private readonly IMemberRoleService _memberRoleService;
    private readonly IPublishedContentQuery _contentQuery;
    private readonly NewsViewModelFactory _newsViewModelFactory;

    public AdminNewsApiController(
        INewsContentService newsContentService,
        IMemberManager memberManager,
        IMemberRoleService memberRoleService,
        IPublishedContentQuery contentQuery,
        NewsViewModelFactory newsViewModelFactory)
    {
        _newsContentService = newsContentService;
        _memberManager = memberManager;
        _memberRoleService = memberRoleService;
        _contentQuery = contentQuery;
        _newsViewModelFactory = newsViewModelFactory;
    }

    [HttpGet]
    public async Task<IActionResult> GetList()
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        var news = _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .Where(content => content.ContentType.Alias == NewsContentAliases.ContentType)
            .OrderByDescending(content => content.UpdateDate)
            .Select(content => new
            {
                id = content.Id,
                title = content.Name,
                newsDate = content.Value<string>("newsDate"),
                author = content.Value<string>("author"),
                url = NewsUrlHelper.GetPath(content)
            });

        return Ok(news);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        IPublishedContent content = _contentQuery.Content(id);
        if (content is null || content.ContentType.Alias != NewsContentAliases.ContentType)
        {
            return NotFound();
        }

        return Ok(NewsInputModel.FromViewModel(_newsViewModelFactory.Create(content)));
    }

    [HttpPost]
    public async Task<IActionResult> Create(NewsInputModel request)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        if (request is null)
        {
            return BadRequest();
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "Укажите заголовок новости." });
        }

        try
        {
            var content = _newsContentService.Create(request);
            return CreatedAtAction(nameof(Get), new { id = content.Id }, NewsInputModel.FromViewModel(_newsViewModelFactory.Create(_contentQuery.Content(content.Id))));
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, NewsInputModel request)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        if (request is null)
        {
            return BadRequest();
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "Укажите заголовок новости." });
        }

        try
        {
            if (_newsContentService.Update(id, request) is false)
            {
                return NotFound();
            }

            IPublishedContent content = _contentQuery.Content(id);
            return Ok(content is null ? request : NewsInputModel.FromViewModel(_newsViewModelFactory.Create(content)));
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        return _newsContentService.Delete(id) ? NoContent() : NotFound();
    }

    private async Task<IActionResult> AuthorizeAsync()
    {
        if (await _memberManager.GetCurrentMemberAsync() is null)
        {
            return Unauthorized();
        }

        return await _memberRoleService.CanWriteNewsAsync() ? null : StatusCode(403);
    }
}
