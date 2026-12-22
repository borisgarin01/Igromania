using System;
using System.Text.Json.Serialization;

namespace Igromania.Web.ViewModels.Comments;

public sealed class CommentViewModel
{
    public int Id { get; set; }
    public int ContentId { get; set; }
    public string AuthorName { get; set; }
    public string Body { get; set; }
    public DateTime CreatedAt { get; set; }

    [JsonIgnore]
    public string MemberId { get; set; }
}
