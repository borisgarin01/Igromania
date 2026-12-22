namespace Igromania.Web.ViewModels.Comments;

public sealed class AddCommentViewModel
{
    public int ContentId { get; set; }
    public string Body { get; set; }
    public string ReturnUrl { get; set; }
}

public sealed class DeleteCommentViewModel
{
    public int Id { get; set; }
    public string ReturnUrl { get; set; }
}
