using System.Collections.Generic;
using System.Text.Json;

namespace Igromania.Web.Live;

public sealed class LiveMaterial
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Pubdate { get; set; } = string.Empty;
    public LiveImage Pic { get; set; }
    public string PicDescription { get; set; } = string.Empty;
    public LiveAuthor Author { get; set; }
    public List<LiveVertical> Verticals { get; set; } = new();
    public List<LiveTag> Tags { get; set; } = new();
    public LiveMetadata Metadata { get; set; }
    public LiveContent Content { get; set; }
    public LiveReviewedObject ReviewedObject { get; set; }
    public double? Mark { get; set; }
    public string Pros { get; set; } = string.Empty;
    public string Cons { get; set; } = string.Empty;
    public string HowPlayed { get; set; } = string.Empty;
    public string Verdict { get; set; } = string.Empty;
    public string Localization { get; set; } = string.Empty;
}
