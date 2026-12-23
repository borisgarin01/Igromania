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
            Title = Text(content, HomePageAliases.PageTitle, fallback.Title),
            Description = Text(content, HomePageAliases.MetaDescription, fallback.Description),
            OgTitle = Text(content, HomePageAliases.OgTitle, fallback.OgTitle),
            OgDescription = Text(content, HomePageAliases.OgDescription, fallback.OgDescription),
            OgImage = Text(content, HomePageAliases.OgImage, fallback.OgImage),
            OgUrl = Text(content, HomePageAliases.OgUrl, fallback.OgUrl),
            OgLocale = Text(content, HomePageAliases.OgLocale, fallback.OgLocale),
            OgSiteName = Text(content, HomePageAliases.OgSiteName, fallback.OgSiteName),
            OgType = Text(content, HomePageAliases.OgType, fallback.OgType),
            CanonicalUrl = Text(content, HomePageAliases.CanonicalUrl, fallback.CanonicalUrl),
            ThemeColor = Text(content, HomePageAliases.ThemeColor, fallback.ThemeColor),
            AppleTitle = Text(content, HomePageAliases.AppleTitle, fallback.AppleTitle),
            Robots = Text(content, HomePageAliases.Robots, fallback.Robots)
        };
    }

    private void MapHeader(HomeViewModel model, IPublishedElement content)
    {
        HeaderViewModel fallback = model.Header;
        model.Header = new HeaderViewModel
        {
            LogoUrl = Text(content, HomePageAliases.HeaderLogoUrl, fallback.LogoUrl),
            LogoWidth = Int(content, HomePageAliases.HeaderLogoWidth, fallback.LogoWidth),
            LogoHeight = Int(content, HomePageAliases.HeaderLogoHeight, fallback.LogoHeight),
            LogoAlt = Text(content, HomePageAliases.HeaderLogoAlt, fallback.LogoAlt)
        };
    }

    private void MapSidebar(HomeViewModel model, IPublishedElement content)
    {
        SidebarViewModel fallback = model.Sidebar;
        model.Sidebar = new SidebarViewModel
        {
            IsOpen = Bool(content, HomePageAliases.SidebarIsOpen, fallback.IsOpen),
            AdUrl = Text(content, HomePageAliases.SidebarAdUrl, fallback.AdUrl),
            AdText = Text(content, HomePageAliases.SidebarAdText, fallback.AdText),
            AdTextColor = Text(content, HomePageAliases.SidebarAdTextColor, fallback.AdTextColor),
            AdBackgroundColor = Text(content, HomePageAliases.SidebarAdBackgroundColor, fallback.AdBackgroundColor)
        };
    }

    private void MapTopBanner(HomeViewModel model, IPublishedElement content)
    {
        model.Main.TopBanner.MinHeight = Text(
            content,
            HomePageAliases.TopBannerMinHeight,
            model.Main.TopBanner.MinHeight);
    }

    private void MapTopStories(HomeViewModel model, IPublishedElement content)
    {
        var blocks = Blocks(content, HomePageAliases.TopStories).ToList();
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
        if (alias is HomeTopStoryAliases.Hero or HomeTopStoryAliases.ImageCard)
        {
            return new TopStoryCellViewModel
            {
                Kind = alias == HomeTopStoryAliases.Hero ? TopStoryCellKind.Hero : TopStoryCellKind.ImageCard,
                Url = Text(content, HomeTopStoryAliases.LinkUrl, null),
                Title = Text(content, HomeTopStoryAliases.Title, null),
                Image = Image(content, HomeTopStoryAliases.ImageUrl, HomeTopStoryAliases.ImageAlt),
                Category = Category(content, HomeTopStoryAliases.CategoryText, HomeTopStoryAliases.CategoryUrl, HomeTopStoryAliases.CategoryIsMania)
            };
        }

        if (alias == HomeTopStoryAliases.TextCard)
        {
            return new TopStoryCellViewModel
            {
                Kind = TopStoryCellKind.TextCard,
                Url = Text(content, HomeTopStoryAliases.LinkUrl, null),
                Title = Text(content, HomeTopStoryAliases.Title, null),
                Excerpt = Text(content, HomeTopStoryAliases.Excerpt, null),
                Category = Category(content, HomeTopStoryAliases.CategoryText, HomeTopStoryAliases.CategoryUrl, HomeTopStoryAliases.CategoryIsMania)
            };
        }

        if (alias == HomeTopStoryAliases.MoreNews)
        {
            return new TopStoryCellViewModel
            {
                Kind = TopStoryCellKind.MoreNews,
                AgeLabel = Text(content, HomeTopStoryAliases.AgeLabel, null),
                ActionText = Text(content, HomeTopStoryAliases.ActionText, null),
                ActionUrl = Text(content, HomeTopStoryAliases.ActionUrl, null)
            };
        }

        if (alias == HomeTopStoryAliases.Advertise)
        {
            return new TopStoryCellViewModel
            {
                Kind = TopStoryCellKind.Advertise,
                ActionText = Text(content, HomeTopStoryAliases.ActionText, null),
                ActionUrl = Text(content, HomeTopStoryAliases.ActionUrl, null)
            };
        }

        return null;
    }

    private void MapCarousels(HomeViewModel model, IPublishedElement content)
    {
        model.Main.CompanyNews.Title = Text(content, HomePageAliases.CompanyNewsTitle, model.Main.CompanyNews.Title);
        model.Main.CompanyNews.TitleUrl = Text(content, HomePageAliases.CompanyNewsTitleUrl, model.Main.CompanyNews.TitleUrl);
        var companySlides = Blocks(content, HomePageAliases.CompanyNewsSlides).ToList();
        if (companySlides.Count > 0)
        {
            model.Main.CompanyNews.Slides = companySlides.Select(block =>
            {
                IPublishedElement item = block.Content;
                return new CompanyNewsSlideViewModel
                {
                    CompanyName = Text(item, HomeCompanyNewsSlideAliases.CompanyName, null),
                    Title = Text(item, HomeCompanyNewsSlideAliases.Title, null),
                    Url = Text(item, HomeCompanyNewsSlideAliases.LinkUrl, null),
                    Image = Image(item, HomeCompanyNewsSlideAliases.ImageUrl, HomeCompanyNewsSlideAliases.ImageAlt),
                    Category = Category(item, HomeCompanyNewsSlideAliases.CategoryText, HomeCompanyNewsSlideAliases.CategoryUrl, HomeCompanyNewsSlideAliases.CategoryIsMania)
                };
            }).ToList();
        }

        model.Main.Reviews.Title = Text(content, HomePageAliases.ReviewsTitle, model.Main.Reviews.Title);
        model.Main.Reviews.TitleUrl = Text(content, HomePageAliases.ReviewsTitleUrl, model.Main.Reviews.TitleUrl);
        var reviewSlides = Blocks(content, HomePageAliases.ReviewsSlides).ToList();
        if (reviewSlides.Count > 0)
        {
            model.Main.Reviews.Slides = reviewSlides.Select(block => MapNewsCard(block.Content)).ToList();
        }

        model.Main.Articles.Title = Text(content, HomePageAliases.ArticlesTitle, model.Main.Articles.Title);
        model.Main.Articles.TitleUrl = Text(content, HomePageAliases.ArticlesTitleUrl, model.Main.Articles.TitleUrl);
        var articleSlides = Blocks(content, HomePageAliases.ArticlesSlides).ToList();
        if (articleSlides.Count > 0)
        {
            model.Main.Articles.Slides = articleSlides.Select(block => MapNewsCard(block.Content)).ToList();
        }

        model.Main.Videos.Title = Text(content, HomePageAliases.VideosTitle, model.Main.Videos.Title);
        model.Main.Videos.TitleUrl = Text(content, HomePageAliases.VideosTitleUrl, model.Main.Videos.TitleUrl);
        string tabs = Text(content, HomePageAliases.VideosTabs, null);
        if (string.IsNullOrWhiteSpace(tabs) is false)
        {
            model.Main.Videos.Tabs = tabs
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select((tab, index) => new CarouselTabViewModel { Text = tab.Trim(), IsActive = index == 0 })
                .ToList();
        }

        var videoSlides = Blocks(content, HomePageAliases.VideosSlides).ToList();
        if (videoSlides.Count > 0)
        {
            model.Main.Videos.Slides = videoSlides.Select(block =>
            {
                IPublishedElement item = block.Content;
                return new VideoSlideViewModel
                {
                    Title = Text(item, HomeVideoSlideAliases.Title, null),
                    Url = Text(item, HomeVideoSlideAliases.LinkUrl, null),
                    Image = Image(item, HomeVideoSlideAliases.ImageUrl, HomeVideoSlideAliases.ImageAlt),
                    Category = Category(item, HomeVideoSlideAliases.CategoryText, HomeVideoSlideAliases.CategoryUrl, HomeVideoSlideAliases.CategoryIsMania),
                    SlideCssClass = "swiper-slide knb-widget--rotate-item HomePageSections_videoCard__LmhT8 knb-widget--rotate-item--auto"
                };
            }).ToList();
        }
    }

    private NewsCardSlideViewModel MapNewsCard(IPublishedElement content) => new()
    {
        Title = Text(content, HomeNewsCardSlideAliases.Title, null),
        Url = Text(content, HomeNewsCardSlideAliases.LinkUrl, null),
        Image = Image(content, HomeNewsCardSlideAliases.ImageUrl, HomeNewsCardSlideAliases.ImageAlt),
        Rating = Text(content, HomeNewsCardSlideAliases.Rating, null),
        RatingBackgroundColor = Text(content, HomeNewsCardSlideAliases.RatingColor, null),
        Category = Category(content, HomeNewsCardSlideAliases.CategoryText, HomeNewsCardSlideAliases.CategoryUrl, HomeNewsCardSlideAliases.CategoryIsMania)
    };

    private void MapPlots(HomeViewModel model, IPublishedElement content)
    {
        PlotsViewModel fallback = model.Main.Plots;
        string partnerUrl = Text(content, HomePageAliases.PlotsPartnerUrl, fallback.Partner?.Url);
        string partnerLogoUrl = Text(content, HomePageAliases.PlotsPartnerLogoUrl, fallback.Partner?.LogoUrl);
        string partnerBackgroundColor = Text(content, HomePageAliases.PlotsPartnerBackgroundColor, fallback.Partner?.BackgroundColor);
        model.Main.Plots = new PlotsViewModel
        {
            VerticalLabel = Text(content, HomePageAliases.PlotsVerticalLabel, fallback.VerticalLabel),
            Title = Text(content, HomePageAliases.PlotsTitle, fallback.Title),
            Image = new ImageViewModel
            {
                Url = Text(content, HomePageAliases.PlotsImageUrl, fallback.Image?.Url),
                Alt = Text(content, HomePageAliases.PlotsImageAlt, fallback.Image?.Alt),
                Title = Text(content, HomePageAliases.PlotsImageTitle, fallback.Image?.Title)
            },
            Partner = string.IsNullOrWhiteSpace(partnerUrl) && string.IsNullOrWhiteSpace(partnerLogoUrl)
                ? null
                : new PartnerViewModel
                {
                    Url = partnerUrl,
                    LogoUrl = partnerLogoUrl,
                    BackgroundColor = partnerBackgroundColor
                },
            FooterText = Text(content, HomePageAliases.PlotsFooterText, fallback.FooterText),
            FooterUrl = Text(content, HomePageAliases.PlotsFooterUrl, fallback.FooterUrl),
            Links = fallback.Links
        };

        var links = Blocks(content, HomePageAliases.PlotsLinks).ToList();
        if (links.Count > 0)
        {
            model.Main.Plots.Links = links.Select(block => new PlotLinkViewModel
            {
                Title = Text(block.Content, HomePlotLinkAliases.Title, null),
                Url = Text(block.Content, HomePlotLinkAliases.LinkUrl, null)
            }).ToList();
        }
    }

    private void MapTops(HomeViewModel model, IPublishedElement content)
    {
        var sections = Blocks(content, HomePageAliases.Tops).ToList();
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
                    Tag = Text(item, HomeTopSectionAliases.Tag, null),
                    TagUrl = Text(item, HomeTopSectionAliases.TagUrl, null),
                    FooterText = Text(item, HomeTopSectionAliases.FooterText, null),
                    FooterUrl = Text(item, HomeTopSectionAliases.FooterUrl, null),
                    Items = Blocks(item, HomeTopSectionAliases.Items).Select(child => new TopItemViewModel
                    {
                        Title = Text(child.Content, HomeTopItemAliases.Title, null),
                        Url = Text(child.Content, HomeTopItemAliases.LinkUrl, null)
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
                Title = Text(content, HomePageAliases.FooterSocialLinksTitle, social.Title),
                TitleStyle = social.TitleStyle,
                Links = MapFooterLinks(content, HomePageAliases.FooterSocialLinks, social.Links)
            },
            new()
            {
                CssClass = info.CssClass,
                Title = Text(content, HomePageAliases.FooterInfoLinksTitle, info.Title),
                TitleStyle = Bool(content, HomePageAliases.FooterInfoLinksHideTitle, false) ? "opacity:0" : null,
                Links = MapFooterLinks(content, HomePageAliases.FooterInfoLinks, info.Links)
            },
            new()
            {
                CssClass = contacts.CssClass,
                Title = Text(content, HomePageAliases.FooterContactLinksTitle, contacts.Title),
                TitleStyle = contacts.TitleStyle,
                Links = MapFooterLinks(content, HomePageAliases.FooterContactLinks, contacts.Links)
            }
        };

        model.Footer.SubscribeTitle = Text(content, HomePageAliases.FooterSubscribeTitle, fallback.SubscribeTitle);
        model.Footer.EmailPlaceholder = Text(content, HomePageAliases.FooterEmailPlaceholder, fallback.EmailPlaceholder);
        model.Footer.CopyrightStartYear = Text(content, HomePageAliases.FooterCopyrightStartYear, fallback.CopyrightStartYear);
        model.Footer.CopyrightEndYear = Text(content, HomePageAliases.FooterCopyrightEndYear, fallback.CopyrightEndYear);
        model.Footer.CopyrightOwner = Text(content, HomePageAliases.FooterCopyrightOwner, fallback.CopyrightOwner);
        model.Footer.AdvertiseText = Text(content, HomePageAliases.FooterAdvertiseText, fallback.AdvertiseText);
        model.Footer.AdvertiseUrl = Text(content, HomePageAliases.FooterAdvertiseUrl, fallback.AdvertiseUrl);
        model.Footer.AgeLabel = Text(content, HomePageAliases.FooterAgeLabel, fallback.AgeLabel);

        string about = Html(content, HomePageAliases.FooterAboutText, fallback.MiddleTextBlocks.ElementAtOrDefault(0));
        string legal = Html(content, HomePageAliases.FooterLegalText, fallback.MiddleTextBlocks.ElementAtOrDefault(1));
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
            Text = Text(block.Content, HomeFooterLinkAliases.Text, null),
            Url = Text(block.Content, HomeFooterLinkAliases.LinkUrl, null),
            Target = Text(block.Content, HomeFooterLinkAliases.Target, null),
            Prefix = Text(block.Content, HomeFooterLinkAliases.Prefix, null),
            IsDesktopHidden = Bool(block.Content, HomeFooterLinkAliases.IsDesktopHidden, false)
        }).ToList();
    }

    private void MapMobileNavigation(HomeViewModel model, IPublishedElement content)
    {
        var items = Blocks(content, HomePageAliases.MobileNavItems).ToList();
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
                    Text = Text(item, HomeMobileNavItemAliases.Text, null),
                    Url = Text(item, HomeMobileNavItemAliases.LinkUrl, null),
                    IsActive = Bool(item, HomeMobileNavItemAliases.IsActive, false),
                    HasChevron = Bool(item, HomeMobileNavItemAliases.HasChevron, false),
                    Children = Blocks(item, HomeMobileNavItemAliases.Children).Select(child => new MobileNavigationChildViewModel
                    {
                        Text = Text(child.Content, HomeMobileNavChildAliases.Text, null),
                        Url = Text(child.Content, HomeMobileNavChildAliases.LinkUrl, null)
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
