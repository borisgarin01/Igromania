using System.Threading.Tasks;
using Igromania.Web.Comments;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Comments;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Security;

namespace Igromania.Web.Controllers;

[Route("comments")]
public class CommentsController : Controller
{
    private const int MaxCommentLength = 2000;

    private readonly ICommentService _commentService;
    private readonly IMemberManager _memberManager;
    private readonly IPublishedContentQuery _contentQuery;
    private readonly IMemberRoleService _memberRoleService;

    public CommentsController(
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

    [HttpPost("add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddCommentViewModel model)
    {
        string returnUrl = Url.IsLocalUrl(model.ReturnUrl) ? model.ReturnUrl : "/";

        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        if (member is null)
        {
            return RedirectToAction("Login", "Account", new { returnUrl });
        }

        if (string.IsNullOrWhiteSpace(model.Body))
        {
            TempData["CommentError"] = "Комментарий не может быть пустым.";
            return Redirect(returnUrl);
        }

        string body = model.Body.Trim();
        if (body.Length > MaxCommentLength)
        {
            TempData["CommentError"] = $"Комментарий не может быть длиннее {MaxCommentLength} символов.";
            return Redirect(returnUrl);
        }

        if (_contentQuery.Content(model.ContentId) is null)
        {
            return NotFound();
        }

        _commentService.Add(model.ContentId, member, body);
        TempData["CommentMessage"] = "Комментарий добавлен.";
        return Redirect(returnUrl);
    }

    [HttpPost("delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(DeleteCommentViewModel model)
    {
        string returnUrl = Url.IsLocalUrl(model.ReturnUrl) ? model.ReturnUrl : "/";

        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        if (member is null)
        {
            return RedirectToAction("Login", "Account", new { returnUrl });
        }

        CommentViewModel comment = _commentService.GetById(model.Id);
        if (comment is null)
        {
            TempData["CommentError"] = "Комментарий не найден.";
            return Redirect(returnUrl);
        }

        bool asAdmin = await _memberRoleService.IsCurrentMemberAdminAsync();
        if (comment.MemberId != member.Id && asAdmin is false)
        {
            TempData["CommentError"] = "Недостаточно прав для удаления комментария.";
            return Redirect(returnUrl);
        }

        _commentService.Delete(comment.Id, member, asAdmin);
        TempData["CommentMessage"] = "Комментарий удалён.";
        return Redirect(returnUrl);
    }
}
