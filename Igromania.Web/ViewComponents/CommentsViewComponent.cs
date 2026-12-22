using System.Threading.Tasks;
using Igromania.Web.Comments;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Comments;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Security;

namespace Igromania.Web.ViewComponents;

public sealed class CommentsViewComponent : ViewComponent
{
    private readonly ICommentService _commentService;
    private readonly IMemberManager _memberManager;
    private readonly IMemberRoleService _memberRoleService;

    public CommentsViewComponent(
        ICommentService commentService,
        IMemberManager memberManager,
        IMemberRoleService memberRoleService)
    {
        _commentService = commentService;
        _memberManager = memberManager;
        _memberRoleService = memberRoleService;
    }

    public async Task<IViewComponentResult> InvokeAsync(int contentId)
    {
        MemberIdentityUser currentMember = await _memberManager.GetCurrentMemberAsync();
        return View(new CommentsViewModel
        {
            ContentId = contentId,
            Comments = _commentService.GetForContent(contentId),
            IsAuthenticated = currentMember is not null,
            IsAdmin = currentMember is not null && await _memberRoleService.IsCurrentMemberAdminAsync(),
            CurrentMemberId = currentMember?.Id
        });
    }
}
