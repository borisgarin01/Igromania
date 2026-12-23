using System;
using System.ComponentModel.DataAnnotations;

namespace Igromania.Web.ViewModels.Api;

public sealed class MemberApiDto
{
    public string Id { get; set; }
    public Guid Key { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
    public string MemberTypeAlias { get; set; }
    public bool IsAdmin { get; set; }
}
