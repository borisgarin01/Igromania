using System;
using System.Collections.Generic;
using System.Linq;
using Igromania.Web.ViewModels.Comments;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Infrastructure.Persistence;

namespace Igromania.Web.Comments;

internal sealed class CommentRow
{
    public int Id { get; set; }
    public int ContentId { get; set; }
    public string MemberId { get; set; }
    public string MemberName { get; set; }
    public string MemberEmail { get; set; }
    public string Body { get; set; }
    public DateTime CreatedAt { get; set; }
}
