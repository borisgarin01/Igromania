using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Headless;

public sealed class HeadlessInfoPageDetail : HeadlessInfoPageSummary
{
    public string Html { get; set; } = string.Empty;
}
