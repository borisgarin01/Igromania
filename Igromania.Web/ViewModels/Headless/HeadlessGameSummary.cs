using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Headless;

public class HeadlessGameSummary
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ReleaseDate { get; set; } = string.Empty;
    public string ReleaseYear { get; set; } = string.Empty;
    public double? Rating { get; set; }
    public IReadOnlyList<string> Genres { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Platforms { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Developers { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Publishers { get; set; } = Array.Empty<string>();
}
