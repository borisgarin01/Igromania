using System;
using System.Collections.Generic;
using System.Linq;
using Igromania.Web.ViewModels.Home;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Core.Services;

namespace Igromania.Web.Cms;

public static class HomeContentWriter
{
    public static void Apply(
        HomeViewModel snapshot,
        IContent home,
        IContentTypeService contentTypeService,
        IJsonSerializer jsonSerializer)
    {
        void Set(string alias, string value)
        {
            if (value is not null)
            {
                home.SetValue(alias, value);
            }
        }

        void SetBool(string alias, bool value) => home.SetValue(alias, value ? "1" : "0");

        string Serialize(BlockListValue value) => jsonSerializer.Serialize(value);
        BlockListValue Blocks(IEnumerable<(string ElementAlias, IEnumerable<(string Alias, string Value)> Values)> blocks) =>
            CreateBlockList(contentTypeService, blocks);

        Set(HomePageAliases.PageTitle, snapshot.Head.Title);
        Set(HomePageAliases.MetaDescription, snapshot.Head.Description);
        Set(HomePageAliases.OgTitle, snapshot.Head.OgTitle);
        Set(HomePageAliases.OgDescription, snapshot.Head.OgDescription);
        Set(HomePageAliases.OgImage, snapshot.Head.OgImage);
        Set(HomePageAliases.OgUrl, snapshot.Head.OgUrl);
        Set(HomePageAliases.OgLocale, snapshot.Head.OgLocale);
        Set(HomePageAliases.OgSiteName, snapshot.Head.OgSiteName);
        Set(HomePageAliases.OgType, snapshot.Head.OgType);
        Set(HomePageAliases.CanonicalUrl, snapshot.Head.CanonicalUrl);
        Set(HomePageAliases.ThemeColor, snapshot.Head.ThemeColor);
        Set(HomePageAliases.AppleTitle, snapshot.Head.AppleTitle);
        Set(HomePageAliases.Robots, snapshot.Head.Robots);

        Set(HomePageAliases.HeaderLogoUrl, snapshot.Header.LogoUrl);
        Set(HomePageAliases.HeaderLogoWidth, snapshot.Header.LogoWidth.ToString());
        Set(HomePageAliases.HeaderLogoHeight, snapshot.Header.LogoHeight.ToString());
        Set(HomePageAliases.HeaderLogoAlt, snapshot.Header.LogoAlt);
        SetBool(HomePageAliases.SidebarIsOpen, snapshot.Sidebar.IsOpen);
        Set(HomePageAliases.SidebarAdUrl, snapshot.Sidebar.AdUrl);
        Set(HomePageAliases.SidebarAdText, snapshot.Sidebar.AdText);
        Set(HomePageAliases.SidebarAdTextColor, snapshot.Sidebar.AdTextColor);
        Set(HomePageAliases.SidebarAdBackgroundColor, snapshot.Sidebar.AdBackgroundColor);
        Set(HomePageAliases.TopBannerMinHeight, snapshot.Main.TopBanner.MinHeight);

        home.SetValue(HomePageAliases.TopStories, Serialize(Blocks(snapshot.Main.TopStories.Cells.Select(cell =>
        {
            string elementAlias = cell.Kind switch
            {
                TopStoryCellKind.Hero => HomeTopStoryAliases.Hero,
                TopStoryCellKind.ImageCard => HomeTopStoryAliases.ImageCard,
                TopStoryCellKind.TextCard => HomeTopStoryAliases.TextCard,
                TopStoryCellKind.MoreNews => HomeTopStoryAliases.MoreNews,
                TopStoryCellKind.Advertise => HomeTopStoryAliases.Advertise,
                _ => throw new InvalidOperationException($"Unsupported top story kind '{cell.Kind}'.")
            };
            var values = new List<(string Alias, string Value)>();
            if (cell.Kind is TopStoryCellKind.Hero or TopStoryCellKind.ImageCard or TopStoryCellKind.TextCard)
            {
                values.Add(("title", cell.Title));
                values.Add(("linkUrl", cell.Url));
                values.Add(("categoryText", cell.Category?.Text));
                values.Add(("categoryUrl", cell.Category?.Url));
                values.Add(("categoryIsMania", cell.Category?.IsMania == true ? "1" : "0"));
            }
            if (cell.Kind is TopStoryCellKind.Hero or TopStoryCellKind.ImageCard)
            {
                values.Add(("imageUrl", cell.Image?.Url));
                values.Add(("imageAlt", cell.Image?.Alt));
            }
            if (cell.Kind == TopStoryCellKind.TextCard)
            {
                values.Add(("excerpt", cell.Excerpt));
            }
            if (cell.Kind is TopStoryCellKind.MoreNews or TopStoryCellKind.Advertise)
            {
                values.Add(("ageLabel", cell.AgeLabel));
                values.Add(("actionText", cell.ActionText));
                values.Add(("actionUrl", cell.ActionUrl));
            }
            return (elementAlias, (IEnumerable<(string Alias, string Value)>)values);
        }))));

        Set(HomePageAliases.CompanyNewsTitle, snapshot.Main.CompanyNews.Title);
        Set(HomePageAliases.CompanyNewsTitleUrl, snapshot.Main.CompanyNews.TitleUrl);
        home.SetValue(HomePageAliases.CompanyNewsSlides, Serialize(Blocks(snapshot.Main.CompanyNews.Slides.Select(slide =>
            (HomeCompanyNewsSlideAliases.Alias, (IEnumerable<(string Alias, string Value)>)new[]
            {
                ("companyName", slide.CompanyName),
                ("title", slide.Title),
                ("linkUrl", slide.Url),
                ("imageUrl", slide.Image?.Url),
                ("imageAlt", slide.Image?.Alt),
                ("categoryText", slide.Category?.Text),
                ("categoryUrl", slide.Category?.Url),
                ("categoryIsMania", slide.Category?.IsMania == true ? "1" : "0")
            })))));

        Set(HomePageAliases.ReviewsTitle, snapshot.Main.Reviews.Title);
        Set(HomePageAliases.ReviewsTitleUrl, snapshot.Main.Reviews.TitleUrl);
        home.SetValue(HomePageAliases.ReviewsSlides, Serialize(Blocks(MapNewsCards(snapshot.Main.Reviews.Slides))));
        Set(HomePageAliases.ArticlesTitle, snapshot.Main.Articles.Title);
        Set(HomePageAliases.ArticlesTitleUrl, snapshot.Main.Articles.TitleUrl);
        home.SetValue(HomePageAliases.ArticlesSlides, Serialize(Blocks(MapNewsCards(snapshot.Main.Articles.Slides))));

        Set(HomePageAliases.VideosTitle, snapshot.Main.Videos.Title);
        Set(HomePageAliases.VideosTitleUrl, snapshot.Main.Videos.TitleUrl);
        Set(HomePageAliases.VideosTabs, string.Join("\n", snapshot.Main.Videos.Tabs.Select(tab => tab.Text)));
        home.SetValue(HomePageAliases.VideosSlides, Serialize(Blocks(snapshot.Main.Videos.Slides.Select(slide =>
            (HomeVideoSlideAliases.Alias, (IEnumerable<(string Alias, string Value)>)new[]
            {
                ("title", slide.Title),
                ("linkUrl", slide.Url),
                ("imageUrl", slide.Image?.Url),
                ("imageAlt", slide.Image?.Alt),
                ("categoryText", slide.Category?.Text),
                ("categoryUrl", slide.Category?.Url),
                ("categoryIsMania", slide.Category?.IsMania == true ? "1" : "0")
            })))));

        Set(HomePageAliases.PlotsVerticalLabel, snapshot.Main.Plots.VerticalLabel);
        Set(HomePageAliases.PlotsTitle, snapshot.Main.Plots.Title);
        Set(HomePageAliases.PlotsImageUrl, snapshot.Main.Plots.Image?.Url);
        Set(HomePageAliases.PlotsImageAlt, snapshot.Main.Plots.Image?.Alt);
        Set(HomePageAliases.PlotsImageTitle, snapshot.Main.Plots.Image?.Title);
        Set(HomePageAliases.PlotsPartnerUrl, snapshot.Main.Plots.Partner?.Url);
        Set(HomePageAliases.PlotsPartnerLogoUrl, snapshot.Main.Plots.Partner?.LogoUrl);
        Set(HomePageAliases.PlotsPartnerBackgroundColor, snapshot.Main.Plots.Partner?.BackgroundColor);
        Set(HomePageAliases.PlotsFooterText, snapshot.Main.Plots.FooterText);
        Set(HomePageAliases.PlotsFooterUrl, snapshot.Main.Plots.FooterUrl);
        home.SetValue(HomePageAliases.PlotsLinks, Serialize(Blocks(snapshot.Main.Plots.Links.Select(link =>
            (HomePlotLinkAliases.Alias, (IEnumerable<(string Alias, string Value)>)new[]
            {
                ("title", link.Title),
                ("linkUrl", link.Url)
            })))));

        home.SetValue(HomePageAliases.Tops, Serialize(Blocks(snapshot.Main.Tops.Sections.Select(topSection =>
        {
            BlockListValue items = Blocks(topSection.Items.Select(item =>
                (HomeTopItemAliases.Alias, (IEnumerable<(string Alias, string Value)>)new[]
                {
                    ("title", item.Title),
                    ("linkUrl", item.Url)
                })));
            return (HomeTopSectionAliases.Alias, (IEnumerable<(string Alias, string Value)>)new[]
            {
                ("tag", topSection.Tag),
                ("tagUrl", topSection.TagUrl),
                ("footerText", topSection.FooterText),
                ("footerUrl", topSection.FooterUrl),
                ("items", Serialize(items))
            });
        }))));

        FooterLinkGroupViewModel social = snapshot.Footer.Groups.ElementAtOrDefault(0);
        FooterLinkGroupViewModel info = snapshot.Footer.Groups.ElementAtOrDefault(1);
        FooterLinkGroupViewModel contacts = snapshot.Footer.Groups.ElementAtOrDefault(2);
        Set(HomePageAliases.FooterSocialLinksTitle, social?.Title);
        home.SetValue(HomePageAliases.FooterSocialLinks, Serialize(Blocks(MapFooterLinks(social?.Links))));
        Set(HomePageAliases.FooterInfoLinksTitle, info?.Title);
        SetBool(HomePageAliases.FooterInfoLinksHideTitle, info?.TitleStyle?.Contains("opacity:0") == true);
        home.SetValue(HomePageAliases.FooterInfoLinks, Serialize(Blocks(MapFooterLinks(info?.Links))));
        Set(HomePageAliases.FooterContactLinksTitle, contacts?.Title);
        home.SetValue(HomePageAliases.FooterContactLinks, Serialize(Blocks(MapFooterLinks(contacts?.Links))));
        Set(HomePageAliases.FooterSubscribeTitle, snapshot.Footer.SubscribeTitle);
        Set(HomePageAliases.FooterEmailPlaceholder, snapshot.Footer.EmailPlaceholder);
        Set(HomePageAliases.FooterAboutText, snapshot.Footer.MiddleTextBlocks.ElementAtOrDefault(0));
        Set(HomePageAliases.FooterLegalText, snapshot.Footer.MiddleTextBlocks.ElementAtOrDefault(1));
        Set(HomePageAliases.FooterCopyrightStartYear, snapshot.Footer.CopyrightStartYear);
        Set(HomePageAliases.FooterCopyrightEndYear, snapshot.Footer.CopyrightEndYear);
        Set(HomePageAliases.FooterCopyrightOwner, snapshot.Footer.CopyrightOwner);
        Set(HomePageAliases.FooterAdvertiseText, snapshot.Footer.AdvertiseText);
        Set(HomePageAliases.FooterAdvertiseUrl, snapshot.Footer.AdvertiseUrl);
        Set(HomePageAliases.FooterAgeLabel, snapshot.Footer.AgeLabel);

        home.SetValue(HomePageAliases.MobileNavItems, Serialize(Blocks(snapshot.MobileNavigation.Items.Select(item =>
        {
            BlockListValue children = Blocks(item.Children.Select(child =>
                (HomeMobileNavChildAliases.Alias, (IEnumerable<(string Alias, string Value)>)new[]
                {
                    ("text", child.Text),
                    ("linkUrl", child.Url)
                })));
            return (HomeMobileNavItemAliases.Alias, (IEnumerable<(string Alias, string Value)>)new[]
            {
                ("text", item.Text),
                ("linkUrl", item.Url),
                ("isActive", item.IsActive ? "1" : "0"),
                ("hasChevron", item.HasChevron ? "1" : "0"),
                ("children", Serialize(children))
            });
        }))));
    }

    private static IEnumerable<(string ElementAlias, IEnumerable<(string Alias, string Value)> Values)> MapNewsCards(
        IEnumerable<NewsCardSlideViewModel> slides) =>
        slides.Select(slide =>
            (HomeNewsCardSlideAliases.Alias, (IEnumerable<(string Alias, string Value)>)new[]
            {
                ("title", slide.Title),
                ("linkUrl", slide.Url),
                ("imageUrl", slide.Image?.Url),
                ("imageAlt", slide.Image?.Alt),
                ("rating", slide.Rating),
                ("ratingColor", slide.RatingBackgroundColor),
                ("categoryText", slide.Category?.Text),
                ("categoryUrl", slide.Category?.Url),
                ("categoryIsMania", slide.Category?.IsMania == true ? "1" : "0")
            }));

    private static IEnumerable<(string ElementAlias, IEnumerable<(string Alias, string Value)> Values)> MapFooterLinks(
        IEnumerable<FooterLinkViewModel> links) =>
        (links ?? Enumerable.Empty<FooterLinkViewModel>()).Select(link =>
            (HomeFooterLinkAliases.Alias, (IEnumerable<(string Alias, string Value)>)new[]
            {
                ("text", link.Text),
                ("linkUrl", link.Url),
                ("target", link.Target),
                ("prefix", link.Prefix),
                ("isDesktopHidden", link.IsDesktopHidden ? "1" : "0")
            }));

    private static BlockListValue CreateBlockList(
        IContentTypeService contentTypeService,
        IEnumerable<(string ElementAlias, IEnumerable<(string Alias, string Value)> Values)> blocks)
    {
        var layout = new List<BlockListLayoutItem>();
        var contentData = new List<BlockItemData>();
        var expose = new List<BlockItemVariation>();

        foreach ((string elementAlias, IEnumerable<(string Alias, string Value)> values) in blocks)
        {
            IContentType elementType = contentTypeService.Get(elementAlias)
                ?? throw new InvalidOperationException($"Element type '{elementAlias}' was not found.");
            Guid contentKey = Guid.NewGuid();
            layout.Add(new BlockListLayoutItem(contentKey));
            var block = new BlockItemData(contentKey, elementType.Key, elementType.Alias);
            foreach ((string alias, object value) in values)
            {
                if (value is not null)
                {
                    block.Values.Add(new BlockPropertyValue { Alias = alias, Value = value });
                }
            }
            contentData.Add(block);
            expose.Add(new BlockItemVariation(contentKey, culture: null, segment: null));
        }

        return new BlockListValue(layout)
        {
            ContentData = contentData,
            Expose = expose
        };
    }
}
