using System;
using System.Collections.Generic;
using System.Linq;
using Igromania.Web.ViewModels.Comments;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Infrastructure.Persistence;

namespace Igromania.Web.Comments;

public sealed class CommentService : ICommentService
{
    private readonly IUmbracoDatabaseFactory _databaseFactory;

    public CommentService(IUmbracoDatabaseFactory databaseFactory)
    {
        _databaseFactory = databaseFactory;
    }

    public IReadOnlyList<CommentViewModel> GetForContent(int contentId)
    {
        using IUmbracoDatabase database = _databaseFactory.CreateDatabase();
        List<CommentRow> rows = database.Fetch<CommentRow>(
            "SELECT Id, ContentId, MemberName, MemberEmail, Body, CreatedAt FROM UserComments WHERE ContentId = @0 ORDER BY CreatedAt DESC",
            contentId);

        return rows.Select(row => new CommentViewModel
        {
            Id = row.Id,
            ContentId = row.ContentId,
            AuthorName = string.IsNullOrWhiteSpace(row.MemberName)
                ? (string.IsNullOrWhiteSpace(row.MemberEmail) ? "Участник" : row.MemberEmail)
                : row.MemberName,
            Body = row.Body,
            CreatedAt = row.CreatedAt
        }).ToList();
    }

    public CommentViewModel GetById(int id)
    {
        using IUmbracoDatabase database = _databaseFactory.CreateDatabase();
        CommentRow row = database.SingleOrDefault<CommentRow>(
            "SELECT Id, ContentId, MemberId, MemberName, MemberEmail, Body, CreatedAt FROM UserComments WHERE Id = @0",
            id);

        return row is null ? null : Map(row);
    }

    public int Add(int contentId, MemberIdentityUser member, string body)
    {
        using IUmbracoDatabase database = _databaseFactory.CreateDatabase();
        return database.ExecuteScalar<int>(
            "INSERT INTO UserComments (ContentId, MemberId, MemberName, MemberEmail, Body) VALUES (@0, @1, @2, @3, @4); SELECT CAST(SCOPE_IDENTITY() AS int);",
            contentId,
            member.Id,
            member.Name,
            member.Email,
            body);
    }

    public bool Update(int id, MemberIdentityUser member, string body, bool asAdmin)
    {
        using IUmbracoDatabase database = _databaseFactory.CreateDatabase();
        return database.Execute(
            "UPDATE UserComments SET Body = @0 WHERE Id = @1 AND (@3 = 1 OR MemberId = @2)",
            body,
            id,
            member.Id,
            asAdmin ? 1 : 0) > 0;
    }

    public bool Delete(int id, MemberIdentityUser member, bool asAdmin)
    {
        using IUmbracoDatabase database = _databaseFactory.CreateDatabase();
        return database.Execute(
            "DELETE FROM UserComments WHERE Id = @0 AND (@2 = 1 OR MemberId = @1)",
            id,
            member.Id,
            asAdmin ? 1 : 0) > 0;
    }

    private static CommentViewModel Map(CommentRow row) => new()
    {
        Id = row.Id,
        ContentId = row.ContentId,
        MemberId = row.MemberId,
        AuthorName = string.IsNullOrWhiteSpace(row.MemberName)
            ? (string.IsNullOrWhiteSpace(row.MemberEmail) ? "Участник" : row.MemberEmail)
            : row.MemberName,
        Body = row.Body,
        CreatedAt = row.CreatedAt
    };

    private sealed class CommentRow
    {
        public int Id { get; set; }
        public int ContentId { get; set; }
        public string MemberId { get; set; }
        public string MemberName { get; set; }
        public string MemberEmail { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
