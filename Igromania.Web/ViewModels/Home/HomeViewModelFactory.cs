using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Igromania.Web.Cms;
using Microsoft.AspNetCore.Hosting;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Strings;

namespace Igromania.Web.ViewModels.Home;

public sealed class HomeViewModelFactory
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    private readonly IWebHostEnvironment _environment;
    private readonly IPublishedValueFallback _publishedValueFallback;

    public HomeViewModelFactory(IWebHostEnvironment environment, IPublishedValueFallback publishedValueFallback)
    {
        _environment = environment;
        _publishedValueFallback = publishedValueFallback;
    }

    public HomeViewModel CreateFromSnapshot()
    {
        string dataPath = System.IO.Path.Combine(_environment.ContentRootPath, "App_Data", "home-data.json");
        string nextDataPath = System.IO.Path.Combine(_environment.ContentRootPath, "App_Data", "next-data.json");

        HomeViewModel model = JsonSerializer.Deserialize<HomeViewModel>(
            System.IO.File.ReadAllText(dataPath),
            SerializerOptions)
            ?? throw new InvalidOperationException($"Could not load home page data from '{dataPath}'.");

        model.NextData = new NextDataViewModel { Json = System.IO.File.ReadAllText(nextDataPath) };

        return model;
    }

    public HomeViewModel Create(IPublishedContent content)
    {
        HomeViewModel snapshot = CreateFromSnapshot();
        if (content is null)
        {
            return snapshot;
        }

        bool isManagedByBackoffice = Bool(content, HomeContentAliases.ComponentsInitialized, false);
        HomeViewModel model = isManagedByBackoffice ? CreateManagedBase(snapshot) : snapshot;

        MapHead(model, content);
        MapHeader(model, content);
        MapSidebar(model, content);
        MapTopBanner(model, content);
        MapTopStories(model, content);
        MapCarousels(model, content);
        MapPlots(model, content);
        MapTops(model, content);
        MapFooter(model, content);
        MapMobileNavigation(model, content);

        model.ContentId = content.Id;
        model.Main.ContentId = content.Id;

        return model;
    }

    private static HomeViewModel CreateManagedBase(HomeViewModel snapshot)
    {
        var model = new HomeViewModel
        {
            Main = new MainViewModel
            {
                CompanyNews = new CompanyNewsViewModel
                {
                    SectionCssClass = snapshot.Main.CompanyNews.SectionCssClass,
                    HasNoTabsTitleClass = snapshot.Main.CompanyNews.HasNoTabsTitleClass
                },
                Reviews = new ReviewsViewModel
                {
                    SectionCssClass = snapshot.Main.Reviews.SectionCssClass,
                    HasNoTabsTitleClass = snapshot.Main.Reviews.HasNoTabsTitleClass
                },
                Articles = new ArticlesViewModel
                {
                    SectionCssClass = snapshot.Main.Articles.SectionCssClass,
                    HasNoTabsTitleClass = snapshot.Main.Articles.HasNoTabsTitleClass
                },
                Videos = new VideosViewModel
                {
                    SectionCssClass = snapshot.Main.Videos.SectionCssClass,
                    HasNoTabsTitleClass = snapshot.Main.Videos.HasNoTabsTitleClass
                }
            },
            Footer = new FooterViewModel
            {
                Groups = snapshot.Footer.Groups
                    .Select(group => new FooterLinkGroupViewModel { CssClass = group.CssClass })
                    .ToList()
            },
            NextData = snapshot.NextData
        };

        return model;
    }

    private void MapHead(HomeViewModel model, IPublishedElement content)
    {
        HeadViewModel fallback = model.Head;
        model.Head = new HeadViewModel
        {
            Title = Text(content, HomeContentAliases.Home.PageTitle, fallback.Title),
            Description = Text(content, HomeContentAliases.Home.MetaDescription, fallback.Description),
            OgTitle = Text(content, HomeContentAliases.Home.OgTitle, fallback.OgTitle),
            OgDescription = Text(content, HomeContentAliases.Home.OgDescription, fallback.OgDescription),
            OgImage = Text(content, HomeContentAliases.Home.OgImage, fallback.OgImage),
            OgUrl = Text(content, HomeContentAliases.Home.OgUrl, fallback.OgUrl),
            OgLocale = Text(content, HomeContentAliases.Home.OgLocale, fallback.OgLocale),
            OgSiteName = Text(content, HomeContentAliases.Home.OgSiteName, fallback.OgSiteName),
            OgType = Text(content, HomeContentAliases.Home.OgType, fallback.OgType),
            CanonicalUrl = Text(content, HomeContentAliases.Home.CanonicalUrl, fallback.CanonicalUrl),
            ThemeColor = Text(content, HomeContentAliases.Home.ThemeColor, fallback.ThemeColor),
            AppleTitle = Text(content, HomeContentAliases.Home.AppleTitle, fallback.AppleTitle),
            Robots = Text(content, HomeContentAliases.Home.Robots, fallback.Robots)
        };
    }

    private void MapHeader(HomeViewModel model, IPublishedElement content)
    {
        HeaderViewModel fallback = model.Header;
        model.Header = new HeaderViewModel
        {
            LogoUrl = Text(content, HomeContentAliases.Home.HeaderLogoUrl, fallback.LogoUrl),
            LogoWidth = Int(content, HomeContentAliases.Home.HeaderLogoWidth, fallback.LogoWidth),
            LogoHeight = Int(content, HomeContentAliases.Home.HeaderLogoHeight, fallback.LogoHeight),
            LogoAlt = Text(content, HomeContentAliases.Home.HeaderLogoAlt, fallback.LogoAlt)
        };
    }

    private void MapSidebar(HomeViewModel model, IPublishedElement content)
    {
        SidebarViewModel fallback = model.Sidebar;
        model.Sidebar = new SidebarViewModel
        {
            IsOpen = Bool(content, HomeContentAliases.Home.SidebarIsOpen, fallback.IsOpen),
            AdUrl = Text(content, HomeContentAliases.Home.SidebarAdUrl, fallback.AdUrl),
            AdText = Text(content, HomeContentAliases.Home.SidebarAdText, fallback.AdText),
            AdTextColor = Text(content, HomeContentAliases.Home.SidebarAdTextColor, fallback.AdTextColor),
            AdBackgroundColor = Text(content, HomeContentAliases.Home.SidebarAdBackgroundColor, fallback.AdBackgroundColor)
        };
    }

    private void MapTopBanner(HomeViewModel model, IPublishedElement content)
    {
        model.Main.TopBanner.MinHeight = Text(
            content,
            HomeContentAliases.Home.TopBannerMinHeight,
            model.Main.TopBanner.MinHeight);
    }

    private void MapTopStories(HomeViewModel model, IPublishedElement content)
    {
        var blocks = Blocks(content, HomeContentAliases.Home.TopStories).ToList();
        if (blocks.Count == 0)
        {
            return;
        }

        var cells = new List<TopStoryCellViewModel>();
        foreach (BlockListItem block in blocks)
        {
            TopStoryCellViewModel cell = MapTopStoryCell(block.Content);
            if (cell is not null)
            {
                cells.Add(cell);
            }
        }

        model.Main.TopStories = new TopStoriesViewModel { Cells = cells };
    }

    private TopStoryCellViewModel MapTopStoryCell(IPublishedElement content)
    {
        string alias = content.ContentType.Alias;
        if (alias is HomeContentAliases.TopStory.Hero or HomeContentAliases.TopStory.ImageCard)
        {
            return new TopStoryCellViewModel
            {
                Kind = alias == HomeContentAliases.TopStory.Hero ? TopStoryCellKind.Hero : TopStoryCellKind.ImageCard,
                Url = Text(content, HomeContentAliases.TopStory.LinkUrl, null),
                Title = Text(content, HomeContentAliases.TopStory.Title, null),
                Image = Image(content, HomeContentAliases.TopStory.ImageUrl, HomeContentAliases.TopStory.ImageAlt),
                Category = Category(content, HomeContentAliases.TopStory.CategoryText, HomeContentAliases.TopStory.CategoryUrl, HomeContentAliases.TopStory.CategoryIsMania)
            };
        }

        if (alias == HomeContentAliases.TopStory.TextCard)
        {
            return new TopStoryCellViewModel
            {
                Kind = TopStoryCellKind.TextCard,
                Url = Text(content, HomeContentAliases.TopStory.LinkUrl, null),
                Title = Text(content, HomeContentAliases.TopStory.Title, null),
                Excerpt = Text(content, HomeContentAliases.TopStory.Excerpt, null),
                Category = Category(content, HomeContentAliases.TopStory.CategoryText, HomeContentAliases.TopStory.CategoryUrl, HomeContentAliases.TopStory.CategoryIsMania)
            };
        }

        if (alias == HomeContentAliases.TopStory.MoreNews)
        {
            return new TopStoryCellViewModel
            {
                Kind = TopStoryCellKind.MoreNews,
                AgeLabel = Text(content, HomeContentAliases.TopStory.AgeLabel, null),
                ActionText = Text(content, HomeContentAliases.TopStory.ActionText, null),
                ActionUrl = Text(content, HomeContentAliases.TopStory.ActionUrl, null)
            };
        }

        if (alias == HomeContentAliases.TopStory.Advertise)
        {
            return new TopStoryCellViewModel
            {
                Kind = TopStoryCellKind.Advertise,
                ActionText = Text(content, HomeContentAliases.TopStory.ActionText, null),
                ActionUrl = Text(content, HomeContentAliases.TopStory.ActionUrl, null)
            };
        }

        return null;
    }

    private void MapCarousels(HomeViewModel model, IPublishedElement content)
    {
        model.Main.CompanyNews.Title = Text(content, HomeContentAliases.Home.CompanyNewsTitle, model.Main.CompanyNews.Title);
        model.Main.CompanyNews.TitleUrl = Text(content, HomeContentAliases.Home.CompanyNewsTitleUrl, model.Main.CompanyNews.TitleUrl);
        var companySlides = Blocks(content, HomeContentAliases.Home.CompanyNewsSlides).ToList();
        if (companySlides.Count > 0)
        {
            model.Main.CompanyNews.Slides = companySlides.Select(block =>
            {
                IPublishedElement item = block.Content;
                return new CompanyNewsSlideViewModel
                {
                    CompanyName = Text(item, HomeContentAliases.CompanyNewsSlide.CompanyName, null),
                    Title = Text(item, HomeContentAliases.CompanyNewsSlide.Title, null),
                    Url = Text(item, HomeContentAliases.CompanyNewsSlide.LinkUrl, null),
                    Image = Image(item, HomeContentAliases.CompanyNewsSlide.ImageUrl, HomeContentAliases.CompanyNewsSlide.ImageAlt),
                    Category = Category(item, HomeContentAliases.CompanyNewsSlide.CategoryText, HomeContentAliases.CompanyNewsSlide.CategoryUrl, HomeContentAliases.CompanyNewsSlide.CategoryIsMania)
                };
            }).ToList();
        }

        model.Main.Reviews.Title = Text(content, HomeContentAliases.Home.ReviewsTitle, model.Main.Reviews.Title);
        model.Main.Reviews.TitleUrl = Text(content, HomeContentAliases.Home.ReviewsTitleUrl, model.Main.Reviews.TitleUrl);
        var reviewSlides = Blocks(content, HomeContentAliases.Home.ReviewsSlides).ToList();
        if (reviewSlides.Count > 0)
        {
            model.Main.Reviews.Slides = reviewSlides.Select(block => MapNewsCard(block.Content)).ToList();
        }

        model.Main.Articles.Title = Text(content, HomeContentAliases.Home.ArticlesTitle, model.Main.Articles.Title);
        model.Main.Articles.TitleUrl = Text(content, HomeContentAliases.Home.ArticlesTitleUrl, model.Main.Articles.TitleUrl);
        var articleSlides = Blocks(content, HomeContentAliases.Home.ArticlesSlides).ToList();
        if (articleSlides.Count > 0)
        {
            model.Main.Articles.Slides = articleSlides.Select(block => MapNewsCard(block.Content)).ToList();
        }

        model.Main.Videos.Title = Text(content, HomeContentAliases.Home.VideosTitle, model.Main.Videos.Title);
        model.Main.Videos.TitleUrl = Text(content, HomeContentAliases.Home.VideosTitleUrl, model.Main.Videos.TitleUrl);
        string tabs = Text(content, HomeContentAliases.Home.VideosTabs, null);
        if (string.IsNullOrWhiteSpace(tabs) is false)
        {
            model.Main.Videos.Tabs = tabs
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select((tab, index) => new CarouselTabViewModel { Text = tab.Trim(), IsActive = index == 0 })
                .ToList();
        }

        var videoSlides = Blocks(content, HomeContentAliases.Home.VideosSlides).ToList();
        if (videoSlides.Count > 0)
        {
            model.Main.Videos.Slides = videoSlides.Select(block =>
            {
                IPublishedElement item = block.Content;
                return new VideoSlideViewModel
                {
                    Title = Text(item, HomeContentAliases.VideoSlide.Title, null),
                    Url = Text(item, HomeContentAliases.VideoSlide.LinkUrl, null),
                    Image = Image(item, HomeContentAliases.VideoSlide.ImageUrl, HomeContentAliases.VideoSlide.ImageAlt),
                    Category = Category(item, HomeContentAliases.VideoSlide.CategoryText, HomeContentAliases.VideoSlide.CategoryUrl, HomeContentAliases.VideoSlide.CategoryIsMania),
                    SlideCssClass = "swiper-slide knb-widget--rotate-item HomePageSections_videoCard__LmhT8 knb-widget--rotate-item--auto"
                };
            }).ToList();
        }
    }

    private NewsCardSlideViewModel MapNewsCard(IPublishedElement content) => new()
    {
        Title = Text(content, HomeContentAliases.NewsCardSlide.Title, null),
        Url = Text(content, HomeContentAliases.NewsCardSlide.LinkUrl, null),
        Image = Image(content, HomeContentAliases.NewsCardSlide.ImageUrl, HomeContentAliases.NewsCardSlide.ImageAlt),
        Rating = Text(content, HomeContentAliases.NewsCardSlide.Rating, null),
        RatingBackgroundColor = Text(content, HomeContentAliases.NewsCardSlide.RatingColor, null),
        Category = Category(content, HomeContentAliases.NewsCardSlide.CategoryText, HomeContentAliases.NewsCardSlide.CategoryUrl, HomeContentAliases.NewsCardSlide.CategoryIsMania)
    };

    private void MapPlots(HomeViewModel model, IPublishedElement content)
    {
        PlotsViewModel fallback = model.Main.Plots;
        string partnerUrl = Text(content, HomeContentAliases.Home.PlotsPartnerUrl, fallback.Partner?.Url);
        string partnerLogoUrl = Text(content, HomeContentAliases.Home.PlotsPartnerLogoUrl, fallback.Partner?.LogoUrl);
        string partnerBackgroundColor = Text(content, HomeContentAliases.Home.PlotsPartnerBackgroundColor, fallback.Partner?.BackgroundColor);
        model.Main.Plots = new PlotsViewModel
        {
            VerticalLabel = Text(content, HomeContentAliases.Home.PlotsVerticalLabel, fallback.VerticalLabel),
            Title = Text(content, HomeContentAliases.Home.PlotsTitle, fallback.Title),
            Image = new ImageViewModel
            {
                Url = Text(content, HomeContentAliases.Home.PlotsImageUrl, fallback.Image?.Url),
                Alt = Text(content, HomeContentAliases.Home.PlotsImageAlt, fallback.Image?.Alt),
                Title = Text(content, HomeContentAliases.Home.PlotsImageTitle, fallback.Image?.Title)
            },
            Partner = string.IsNullOrWhiteSpace(partnerUrl) && string.IsNullOrWhiteSpace(partnerLogoUrl)
                ? null
                : new PartnerViewModel
                {
                    Url = partnerUrl,
                    LogoUrl = partnerLogoUrl,
                    BackgroundColor = partnerBackgroundColor
                },
            FooterText = Text(content, HomeContentAliases.Home.PlotsFooterText, fallback.FooterText),
            FooterUrl = Text(content, HomeContentAliases.Home.PlotsFooterUrl, fallback.FooterUrl),
            Links = fallback.Links
        };

        var links = Blocks(content, HomeContentAliases.Home.PlotsLinks).ToList();
        if (links.Count > 0)
        {
            model.Main.Plots.Links = links.Select(block => new PlotLinkViewModel
            {
                Title = Text(block.Content, HomeContentAliases.PlotLink.Title, null),
                Url = Text(block.Content, HomeContentAliases.PlotLink.LinkUrl, null)
            }).ToList();
        }
    }

    private void MapTops(HomeViewModel model, IPublishedElement content)
    {
        var sections = Blocks(content, HomeContentAliases.Home.Tops).ToList();
        if (sections.Count == 0)
        {
            return;
        }

        model.Main.Tops = new TopsViewModel
        {
            Sections = sections.Select(block =>
            {
                IPublishedElement item = block.Content;
                return new TopSectionViewModel
                {
                    Tag = Text(item, HomeContentAliases.TopSection.Tag, null),
                    TagUrl = Text(item, HomeContentAliases.TopSection.TagUrl, null),
                    FooterText = Text(item, HomeContentAliases.TopSection.FooterText, null),
                    FooterUrl = Text(item, HomeContentAliases.TopSection.FooterUrl, null),
                    Items = Blocks(item, HomeContentAliases.TopSection.Items).Select(child => new TopItemViewModel
                    {
                        Title = Text(child.Content, HomeContentAliases.TopItem.Title, null),
                        Url = Text(child.Content, HomeContentAliases.TopItem.LinkUrl, null)
                    }).ToList()
                };
            }).ToList()
        };
    }

    private void MapFooter(HomeViewModel model, IPublishedElement content)
    {
        FooterViewModel fallback = model.Footer;
        FooterLinkGroupViewModel social = fallback.Groups.ElementAtOrDefault(0) ?? new FooterLinkGroupViewModel();
        FooterLinkGroupViewModel info = fallback.Groups.ElementAtOrDefault(1) ?? new FooterLinkGroupViewModel();
        FooterLinkGroupViewModel contacts = fallback.Groups.ElementAtOrDefault(2) ?? new FooterLinkGroupViewModel();

        model.Footer.Groups = new List<FooterLinkGroupViewModel>
        {
            new()
            {
                CssClass = social.CssClass,
                Title = Text(content, HomeContentAliases.Home.FooterSocialLinksTitle, social.Title),
                TitleStyle = social.TitleStyle,
                Links = MapFooterLinks(content, HomeContentAliases.Home.FooterSocialLinks, social.Links)
            },
            new()
            {
                CssClass = info.CssClass,
                Title = Text(content, HomeContentAliases.Home.FooterInfoLinksTitle, info.Title),
                TitleStyle = Bool(content, HomeContentAliases.Home.FooterInfoLinksHideTitle, false) ? "opacity:0" : null,
                Links = MapFooterLinks(content, HomeContentAliases.Home.FooterInfoLinks, info.Links)
            },
            new()
            {
                CssClass = contacts.CssClass,
                Title = Text(content, HomeContentAliases.Home.FooterContactLinksTitle, contacts.Title),
                TitleStyle = contacts.TitleStyle,
                Links = MapFooterLinks(content, HomeContentAliases.Home.FooterContactLinks, contacts.Links)
            }
        };

        model.Footer.SubscribeTitle = Text(content, HomeContentAliases.Home.FooterSubscribeTitle, fallback.SubscribeTitle);
        model.Footer.EmailPlaceholder = Text(content, HomeContentAliases.Home.FooterEmailPlaceholder, fallback.EmailPlaceholder);
        model.Footer.CopyrightStartYear = Text(content, HomeContentAliases.Home.FooterCopyrightStartYear, fallback.CopyrightStartYear);
        model.Footer.CopyrightEndYear = Text(content, HomeContentAliases.Home.FooterCopyrightEndYear, fallback.CopyrightEndYear);
        model.Footer.CopyrightOwner = Text(content, HomeContentAliases.Home.FooterCopyrightOwner, fallback.CopyrightOwner);
        model.Footer.AdvertiseText = Text(content, HomeContentAliases.Home.FooterAdvertiseText, fallback.AdvertiseText);
        model.Footer.AdvertiseUrl = Text(content, HomeContentAliases.Home.FooterAdvertiseUrl, fallback.AdvertiseUrl);
        model.Footer.AgeLabel = Text(content, HomeContentAliases.Home.FooterAgeLabel, fallback.AgeLabel);

        string about = Html(content, HomeContentAliases.Home.FooterAboutText, fallback.MiddleTextBlocks.ElementAtOrDefault(0));
        string legal = Html(content, HomeContentAliases.Home.FooterLegalText, fallback.MiddleTextBlocks.ElementAtOrDefault(1));
        model.Footer.MiddleTextBlocks = new List<string> { about, legal }.Where(block => block is not null).ToList();
    }

    private List<FooterLinkViewModel> MapFooterLinks(IPublishedElement content, string alias, List<FooterLinkViewModel> fallback)
    {
        var blocks = Blocks(content, alias).ToList();
        if (blocks.Count == 0)
        {
            return fallback ?? new List<FooterLinkViewModel>();
        }

        return blocks.Select(block => new FooterLinkViewModel
        {
            Text = Text(block.Content, HomeContentAliases.FooterLink.Text, null),
            Url = Text(block.Content, HomeContentAliases.FooterLink.LinkUrl, null),
            Target = Text(block.Content, HomeContentAliases.FooterLink.Target, null),
            Prefix = Text(block.Content, HomeContentAliases.FooterLink.Prefix, null),
            IsDesktopHidden = Bool(block.Content, HomeContentAliases.FooterLink.IsDesktopHidden, false)
        }).ToList();
    }

    private void MapMobileNavigation(HomeViewModel model, IPublishedElement content)
    {
        var items = Blocks(content, HomeContentAliases.Home.MobileNavItems).ToList();
        if (items.Count == 0)
        {
            return;
        }

        model.MobileNavigation = new MobileNavigationViewModel
        {
            Items = items.Select(block =>
            {
                IPublishedElement item = block.Content;
                return new MobileNavigationItemViewModel
                {
                    Text = Text(item, HomeContentAliases.MobileNavItem.Text, null),
                    Url = Text(item, HomeContentAliases.MobileNavItem.LinkUrl, null),
                    IsActive = Bool(item, HomeContentAliases.MobileNavItem.IsActive, false),
                    HasChevron = Bool(item, HomeContentAliases.MobileNavItem.HasChevron, false),
                    Children = Blocks(item, HomeContentAliases.MobileNavItem.Children).Select(child => new MobileNavigationChildViewModel
                    {
                        Text = Text(child.Content, HomeContentAliases.MobileNavChild.Text, null),
                        Url = Text(child.Content, HomeContentAliases.MobileNavChild.LinkUrl, null)
                    }).ToList()
                };
            }).ToList()
        };
    }

    private ImageViewModel Image(IPublishedElement content, string urlAlias, string altAlias) => new()
    {
        Url = Text(content, urlAlias, null),
        Alt = Text(content, altAlias, string.Empty)
    };

    private CategoryViewModel Category(IPublishedElement content, string textAlias, string urlAlias, string isManiaAlias) => new()
    {
        Text = Text(content, textAlias, null),
        Url = Text(content, urlAlias, null),
        IsMania = Bool(content, isManiaAlias, false)
    };

    private string Text(IPublishedElement content, string alias, string fallback) =>
        HasValue(content, alias)
            ? content.Value<string>(_publishedValueFallback, alias) ?? fallback
            : fallback;

    private string Html(IPublishedElement content, string alias, string fallback)
    {
        if (HasValue(content, alias) is false)
        {
            return fallback;
        }

        return content.Value<IHtmlEncodedString>(_publishedValueFallback, alias)?.ToHtmlString()
            ?? content.Value<string>(_publishedValueFallback, alias)
            ?? fallback;
    }

    private bool Bool(IPublishedElement content, string alias, bool fallback) =>
        HasValue(content, alias)
            ? content.Value<bool>(_publishedValueFallback, alias)
            : fallback;

    private int Int(IPublishedElement content, string alias, int fallback)
    {
        string value = Text(content, alias, null);
        return int.TryParse(value, out var result) ? result : fallback;
    }

    private IEnumerable<BlockListItem> Blocks(IPublishedElement content, string alias) =>
        HasValue(content, alias)
            ? content.Value<IEnumerable<BlockListItem>>(_publishedValueFallback, alias) ?? Enumerable.Empty<BlockListItem>()
            : Enumerable.Empty<BlockListItem>();

    private static bool HasValue(IPublishedElement content, string alias) =>
        content.GetProperty(alias)?.HasValue() == true;
}
