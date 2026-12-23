using System.Threading.Tasks;
using Umbraco.Cms.Core.Security;

namespace Igromania.Web.Cms;

public interface IMemberRoleService
{
    Task<bool> IsCurrentMemberAdminAsync();

    Task<bool> CanWriteReviewsAsync();

    Task<bool> CanWriteNewsAsync();
}
