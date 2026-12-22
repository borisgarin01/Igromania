using System.Collections.Generic;
using Igromania.Web.ViewModels.Home;

namespace Igromania.Web.ViewModels.Review;

public sealed class ReviewViewModel
{
    public int ContentId { get; set; }
    public HeadViewModel Head { get; set; } = new();
    public HeaderViewModel Header { get; set; } = new();
    public SidebarViewModel Sidebar { get; set; } = new();
    public FooterViewModel Footer { get; set; } = new();
    public MobileNavigationViewModel MobileNavigation { get; set; } = new();

    public string Title { get; set; }
    public string MaterialId { get; set; }
    public string ReviewSlug { get; set; }
    public string ReviewDate { get; set; }
    public string Author { get; set; }
    public string AuthorUrl { get; set; }
    public List<string> Tags { get; set; } = new();
    public string GameTitle { get; set; }
    public string GameCoverUrl { get; set; }
    public string GameCoverAlt { get; set; }
    public string CoverImageUrl { get; set; }
    public string CoverImageAlt { get; set; }
    public string CoverCaption { get; set; }
    public string Rating { get; set; }
    public string RatingColor { get; set; }
    public string UserRating { get; set; }
    public string UserRatingColor { get; set; }
    public string BodyHtml { get; set; }
    public string Verdict { get; set; }
    public List<string> Pros { get; set; } = new();
    public List<string> Cons { get; set; } = new();
    public List<string> HowWePlayed { get; set; } = new();
    public string Localization { get; set; }
    public List<ReviewRelatedLinkViewModel> Related { get; set; } = new();
    public string RelatedAllUrl { get; set; }
    public string Url { get; set; }
}

public sealed class ReviewRelatedLinkViewModel
{
    public string Title { get; set; }
    public string Url { get; set; }
}
