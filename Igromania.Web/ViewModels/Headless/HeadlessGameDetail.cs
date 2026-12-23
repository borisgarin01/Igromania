using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Headless;

public sealed class HeadlessGameDetail : HeadlessGameSummary
{
    public IReadOnlyList<HeadlessGameReview> Reviews { get; set; } = Array.Empty<HeadlessGameReview>();
}
