using System;
using System.Collections.Generic;
using System.Globalization;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Listing;

public sealed class ContentListingItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Url { get; set; }
    public string ImageUrl { get; set; }
    public string Category { get; set; }
    public string Date { get; set; }
    public string Author { get; set; }
}
