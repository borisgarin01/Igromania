using System;
using System.Collections.Generic;
using System.Globalization;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Listing;

public sealed class ContentListingViewModel
{
    public HeadViewModel Head { get; set; } = new();
    public HeaderViewModel Header { get; set; } = new();
    public SidebarViewModel Sidebar { get; set; } = new();
    public FooterViewModel Footer { get; set; } = new();
    public MobileNavigationViewModel MobileNavigation { get; set; } = new();
    public string Title { get; set; }
    public IReadOnlyList<ContentListingItemViewModel> Items { get; set; } = new List<ContentListingItemViewModel>();

    public string BasePath { get; set; } = "/";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 18;
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;

    public bool ShowRatingFilter { get; set; }
    public string RatingFilter { get; set; }
    public bool IsGamesListing { get; set; }
    public string SearchQuery { get; set; }
    public bool IsSearch { get; set; }
    public string Genre { get; set; }
    public string Platform { get; set; }
    public IReadOnlyList<string> Genres { get; set; } = new List<string>();
    public IReadOnlyList<string> Platforms { get; set; } = new List<string>();

    public string PageUrl(int page) => BuildUrl(page, RatingFilter);

    public string FilterByRating(string rating) => BuildUrl(1, rating);

    private string BuildUrl(int page, string rating)
    {
        var query = new List<string>();
        if (string.IsNullOrWhiteSpace(SearchQuery) is false)
        {
            query.Add("q=" + Uri.EscapeDataString(SearchQuery));
        }

        if (string.IsNullOrWhiteSpace(rating) is false)
        {
            query.Add("rating=" + Uri.EscapeDataString(rating));
        }

        if (string.IsNullOrWhiteSpace(Genre) is false)
        {
            query.Add("genre=" + Uri.EscapeDataString(Genre));
        }

        if (string.IsNullOrWhiteSpace(Platform) is false)
        {
            query.Add("platform=" + Uri.EscapeDataString(Platform));
        }

        if (page > 1)
        {
            query.Add("page=" + page.ToString(CultureInfo.InvariantCulture));
        }

        string path = string.IsNullOrWhiteSpace(BasePath) ? "/" : BasePath;
        return query.Count == 0 ? path : path + "?" + string.Join("&", query);
    }
}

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
