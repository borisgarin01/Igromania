using System.Threading.Tasks;
using Umbraco.Cms.Core.Security;

namespace Igromania.Web.Cms;

public interface IMemberRoleService
{
    Task<bool> IsCurrentMemberAdminAsync();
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
}
