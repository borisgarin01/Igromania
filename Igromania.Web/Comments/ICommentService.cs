using System.Collections.Generic;
using Igromania.Web.ViewModels.Comments;
using Umbraco.Cms.Core.Security;

namespace Igromania.Web.Comments;

public interface ICommentService
{
    IReadOnlyList<CommentViewModel> GetForContent(int contentId);

    CommentViewModel GetById(int id);

    int Add(int contentId, MemberIdentityUser member, string body);

    bool Update(int id, MemberIdentityUser member, string body, bool asAdmin);

    bool Delete(int id, MemberIdentityUser member, bool asAdmin);
}
