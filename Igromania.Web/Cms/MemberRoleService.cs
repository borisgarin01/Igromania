using System.Threading.Tasks;
using Umbraco.Cms.Core.Security;

namespace Igromania.Web.Cms;

public interface IMemberRoleService
{
    Task<bool> IsCurrentMemberAdminAsync();

    Task<bool> CanWriteReviewsAsync();

    Task<bool> CanWriteNewsAsync();
}

public sealed class MemberRoleService : IMemberRoleService
{
    private readonly IMemberManager _memberManager;

    public MemberRoleService(IMemberManager memberManager)
    {
        _memberManager = memberManager;
    }

    public Task<bool> IsCurrentMemberAdminAsync() =>
        _memberManager.IsMemberAuthorizedAsync(allowGroups: new[] { MemberRoles.Admin });

    public Task<bool> CanWriteReviewsAsync() =>
        _memberManager.IsMemberAuthorizedAsync(allowGroups: new[] { MemberRoles.Admin, MemberRoles.Editor });

    public Task<bool> CanWriteNewsAsync() =>
        _memberManager.IsMemberAuthorizedAsync(allowGroups: new[] { MemberRoles.Admin, MemberRoles.Editor });
}
