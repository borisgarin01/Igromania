using System;
using System.Collections.Generic;

namespace Igromania.Web.ViewModels.Api;

public sealed class GameApiDto : ContentItemDto
{
    public string Description { get; set; }
    public string Localization { get; set; }
    public IReadOnlyList<ContentItemDto> Genres { get; set; } = new List<ContentItemDto>();
    public IReadOnlyList<ContentItemDto> Developers { get; set; } = new List<ContentItemDto>();
    public IReadOnlyList<ContentItemDto> Publishers { get; set; } = new List<ContentItemDto>();
    public IReadOnlyList<ContentItemDto> Platforms { get; set; } = new List<ContentItemDto>();
}
