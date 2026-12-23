using System.Collections.Generic;
using System.Text.Json;

namespace Igromania.Web.Live;

public sealed class LiveBlock
{
    public string Type { get; set; } = string.Empty;
    public JsonElement Data { get; set; }
}
