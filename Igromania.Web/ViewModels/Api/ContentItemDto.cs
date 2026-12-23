using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Api;

public class ContentItemDto
{
    public int Id { get; set; }
    public Guid Key { get; set; }
    public string Name { get; set; }
    public string Title { get; set; }
    public string ContentType { get; set; }
    public string Url { get; set; }
}
