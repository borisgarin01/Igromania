using System;
using System.Linq;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.Reviews;
using Igromania.Web.ViewModels.Review;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Security;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/admin/reviews")]
public sealed class AdminReviewsApiController : ControllerBase
{
    private readonly IReviewContentService _reviewContentService;
    private readonly IMemberManager _memberManager;
    private readonly IMemberRoleService _memberRoleService;
    private readonly IPublishedContentQuery _contentQuery;
    private readonly ReviewViewModelFactory _reviewViewModelFactory;

    public AdminReviewsApiController(
        IReviewContentService reviewContentService,
        IMemberManager memberManager,
        IMemberRoleService memberRoleService,
        IPublishedContentQuery contentQuery,
        ReviewViewModelFactory reviewViewModelFactory)
    {
        _reviewContentService = reviewContentService;
        _memberManager = memberManager;
        _memberRoleService = memberRoleService;
        _contentQuery = contentQuery;
        _reviewViewModelFactory = reviewViewModelFactory;
    }

    [HttpGet]
    public async Task<IActionResult> GetList()
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        var reviews = _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .Where(content => content.ContentType.Alias == ReviewContentAliases.ContentType)
            .OrderByDescending(content => content.UpdateDate)
            .Select(content => new
            {
                id = content.Id,
                title = content.Name,
                reviewDate = content.Value<string>("reviewDate"),
                author = content.Value<string>("author"),
                url = ReviewUrlHelper.GetPath(content)
            });

        return Ok(reviews);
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
        if (content is null || content.ContentType.Alias != ReviewContentAliases.ContentType)
        {
            return NotFound();
        }

        return Ok(ReviewInputModel.FromViewModel(_reviewViewModelFactory.Create(content)));
    }

    [HttpPost]
    public async Task<IActionResult> Create(ReviewInputModel request)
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
            return BadRequest(new { message = "Укажите заголовок обзора." });
        }

        try
        {
            var content = _reviewContentService.Create(request);
            return CreatedAtAction(nameof(Get), new { id = content.Id }, await GetReviewInputAsync(content.Id, request));
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ReviewInputModel request)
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
            return BadRequest(new { message = "Укажите заголовок обзора." });
        }

        try
        {
            if (_reviewContentService.Update(id, request) is false)
            {
                return NotFound();
            }

            return Ok(await GetReviewInputAsync(id, request));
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

        return _reviewContentService.Delete(id) ? NoContent() : NotFound();
    }

    private async Task<IActionResult> AuthorizeAsync()
    {
        if (await _memberManager.GetCurrentMemberAsync() is null)
        {
            return Unauthorized();
        }

        return await _memberRoleService.CanWriteReviewsAsync() ? null : StatusCode(403);
    }

    private Task<ReviewInputModel> GetReviewInputAsync(int id, ReviewInputModel fallback)
    {
        IPublishedContent content = _contentQuery.Content(id);
        ReviewInputModel result = content is null || content.ContentType.Alias != ReviewContentAliases.ContentType
            ? fallback
            : ReviewInputModel.FromViewModel(_reviewViewModelFactory.Create(content));
        return Task.FromResult(result);
    }
}
