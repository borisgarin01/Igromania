using System.Collections.Generic;
using System.Text.Json;

namespace Igromania.Web.Live;

public sealed class LiveGame
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public LiveImage Image { get; set; }
    public LiveGameReleaseDate ReleaseDate { get; set; }
    public double? Mark { get; set; }
    public List<LiveNamedItem> Genres { get; set; } = new();
    public List<LiveNamedItem> Platforms { get; set; } = new();
    public List<LiveNamedItem> Developers { get; set; } = new();
    public List<LiveNamedItem> Publishers { get; set; } = new();
}
