using System.Collections.Generic;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Game;

public sealed class GameEntry
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ImageThumb { get; set; } = string.Empty;
    public string ReleaseDate { get; set; } = string.Empty;
    public string ReleaseYear { get; set; } = string.Empty;
    public double? Mark { get; set; }
    public List<string> Genres { get; set; } = new();
    public List<string> Platforms { get; set; } = new();
    public List<string> Developers { get; set; } = new();
    public List<string> Publishers { get; set; } = new();
    public List<GameReviewEntry> Reviews { get; set; } = new();
}
