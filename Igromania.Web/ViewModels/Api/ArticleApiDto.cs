using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Api;

public sealed class ArticleApiDto : ContentItemDto
{
    public string Text { get; set; }
    public string ImageUrl { get; set; }
    public ContentItemDto Category { get; set; }
}
