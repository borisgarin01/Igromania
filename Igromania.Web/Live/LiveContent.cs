using System.Collections.Generic;
using System.Text.Json;

namespace Igromania.Web.Live;

public sealed class LiveContent
{
    public List<LiveBlock> Data { get; set; } = new();
}
