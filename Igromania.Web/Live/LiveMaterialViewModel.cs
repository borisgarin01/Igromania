using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Igromania.Web.Cms;
using Igromania.Web.Live;
using Igromania.Web.ViewModels.Home;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.ViewModels.Live;

public sealed class LiveMaterialViewModel
{
    public HeadViewModel Head { get; set; } = new();
    public HeaderViewModel Header { get; set; } = new();
    public SidebarViewModel Sidebar { get; set; } = new();
    public FooterViewModel Footer { get; set; } = new();
    public MobileNavigationViewModel MobileNavigation { get; set; } = new();

    public string Title { get; set; } = string.Empty;
    public string DateText { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ContentTypeLabel { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public string CoverImageAlt { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
}
