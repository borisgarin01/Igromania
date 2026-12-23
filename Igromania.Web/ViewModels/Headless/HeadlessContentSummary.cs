using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Headless;

public class HeadlessContentSummary
{
    public int Id { get; set; }
    public Guid Key { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public string MaterialId { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public string CoverImageAlt { get; set; } = string.Empty;
    public string CoverCaption { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string CategoryUrl { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string AuthorUrl { get; set; } = string.Empty;
    public int? AuthorId { get; set; }
    public IReadOnlyList<string> Tags { get; set; } = Array.Empty<string>();
    public DateTime UpdatedAt { get; set; }
}
