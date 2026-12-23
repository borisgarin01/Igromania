using System.Collections.Generic;
using System.Text.Json;

namespace Igromania.Web.Live;

public sealed class LiveVertical
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool Public { get; set; }
}
