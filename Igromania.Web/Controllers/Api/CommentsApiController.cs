using System.Collections.Generic;
using System.Threading.Tasks;
using Igromania.Web.Comments;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Api;
using Igromania.Web.ViewModels.Comments;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Security;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/comments")]
public sealed class CommentsApiController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly IMemberManager _memberManager;
    private readonly IPublishedContentQuery _contentQuery;
    private readonly IMemberRoleService _memberRoleService;

    public CommentsApiController(
        ICommentService commentService,
        IMemberManager memberManager,
        IPublishedContentQuery contentQuery,
        IMemberRoleService memberRoleService)
    {
        _commentService = commentService;
        _memberManager = memberManager;
        _contentQuery = contentQuery;
        _memberRoleService = memberRoleService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<CommentViewModel>> GetForContent([FromQuery] int contentId)
    {
        if (contentId <= 0)
        {
            return BadRequest(new { message = "Укажите contentId." });
        }

        return Ok(_commentService.GetForContent(contentId));
    }

    [HttpGet("{id:int}")]
    public ActionResult<CommentViewModel> Get(int id)
    {
        CommentViewModel comment = _commentService.GetById(id);
        return comment is null ? NotFound() : Ok(comment);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ApiCreateCommentRequest request)
    {
        if (request is null)
        {
            return BadRequest();
        }

        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        if (member is null)
        {
            return Unauthorized();
        }

        if (_contentQuery.Content(request.ContentId) is null)
        {
            return NotFound(new { message = "Контент не найден." });
        }

        int id = _commentService.Add(request.ContentId, member, request.Body.Trim());
        return CreatedAtAction(nameof(Get), new { id }, _commentService.GetById(id));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ApiUpdateCommentRequest request)
    {
        if (request is null)
        {
            return BadRequest();
        }

        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        if (member is null)
        {
            return Unauthorized();
        }

        CommentViewModel existing = _commentService.GetById(id);
        if (existing is null)
        {
            return NotFound();
        }

        bool asAdmin = await _memberRoleService.IsCurrentMemberAdminAsync();

        if (existing.MemberId != member.Id && asAdmin is false)
        {
            return StatusCode(403);
        }

        _commentService.Update(id, member, request.Body.Trim(), asAdmin);
        return Ok(_commentService.GetById(id));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        if (member is null)
        {
            return Unauthorized();
        }

        CommentViewModel existing = _commentService.GetById(id);
        if (existing is null)
        {
            return NotFound();
        }

        bool asAdmin = await _memberRoleService.IsCurrentMemberAdminAsync();

        if (existing.MemberId != member.Id && asAdmin is false)
        {
            return StatusCode(403);
        }

        return _commentService.Delete(id, member, asAdmin) ? NoContent() : NotFound();
    }
}
