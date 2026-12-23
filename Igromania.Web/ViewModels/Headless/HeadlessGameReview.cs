using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Headless;

public sealed class HeadlessGameReview
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public double? Rating { get; set; }
}
