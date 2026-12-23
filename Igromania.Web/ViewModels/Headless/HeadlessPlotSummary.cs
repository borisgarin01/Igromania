using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Headless;

public class HeadlessPlotSummary
{
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Pubdate { get; set; } = string.Empty;
    public string PartnerName { get; set; } = string.Empty;
    public int MaterialCount { get; set; }
}
