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

public sealed class LiveImage
{
    public string Thumb { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
}

public sealed class LiveAuthor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public sealed class LiveTag
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}

public sealed class LiveVertical
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool Public { get; set; }
}

public sealed class LiveMetadata
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed class LiveContent
{
    public List<LiveBlock> Data { get; set; } = new();
}

public sealed class LiveBlock
{
    public string Type { get; set; } = string.Empty;
    public JsonElement Data { get; set; }
}

public sealed class LiveReviewedObject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Pic { get; set; }
}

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

public sealed class LiveGameReleaseDate
{
    public string String { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
}

public sealed class LiveNamedItem
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}
