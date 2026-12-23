using System.Collections.Generic;
using System.Text.Json;

namespace Igromania.Web.Live;

public sealed class LiveReviewedObject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Pic { get; set; }
}
