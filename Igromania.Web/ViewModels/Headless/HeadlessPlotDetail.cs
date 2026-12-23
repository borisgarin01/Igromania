using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Headless;

public sealed class HeadlessPlotDetail : HeadlessPlotSummary
{
    public string PartnerLink { get; set; } = string.Empty;
    public string PartnerLogo { get; set; } = string.Empty;
    public IReadOnlyList<HeadlessPlotMaterial> Materials { get; set; } = Array.Empty<HeadlessPlotMaterial>();
}
