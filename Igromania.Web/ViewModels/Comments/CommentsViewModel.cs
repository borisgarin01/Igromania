using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Comments;

public sealed class CommentsViewModel
{
    public int ContentId { get; set; }
    public IReadOnlyList<CommentViewModel> Comments { get; set; } = new List<CommentViewModel>();
    public bool IsAuthenticated { get; set; }
    public bool IsAdmin { get; set; }
    public string CurrentMemberId { get; set; }
}
