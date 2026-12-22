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

        Set(HomeContentAliases.Home.PageTitle, snapshot.Head.Title);
        Set(HomeContentAliases.Home.MetaDescription, snapshot.Head.Description);
        Set(HomeContentAliases.Home.OgTitle, snapshot.Head.OgTitle);
        Set(HomeContentAliases.Home.OgDescription, snapshot.Head.OgDescription);
        Set(HomeContentAliases.Home.OgImage, snapshot.Head.OgImage);
        Set(HomeContentAliases.Home.OgUrl, snapshot.Head.OgUrl);
        Set(HomeContentAliases.Home.OgLocale, snapshot.Head.OgLocale);
        Set(HomeContentAliases.Home.OgSiteName, snapshot.Head.OgSiteName);
        Set(HomeContentAliases.Home.OgType, snapshot.Head.OgType);
        Set(HomeContentAliases.Home.CanonicalUrl, snapshot.Head.CanonicalUrl);
        Set(HomeContentAliases.Home.ThemeColor, snapshot.Head.ThemeColor);
        Set(HomeContentAliases.Home.AppleTitle, snapshot.Head.AppleTitle);
        Set(HomeContentAliases.Home.Robots, snapshot.Head.Robots);

        Set(HomeContentAliases.Home.HeaderLogoUrl, snapshot.Header.LogoUrl);
        Set(HomeContentAliases.Home.HeaderLogoWidth, snapshot.Header.LogoWidth.ToString());
        Set(HomeContentAliases.Home.HeaderLogoHeight, snapshot.Header.LogoHeight.ToString());
        Set(HomeContentAliases.Home.HeaderLogoAlt, snapshot.Header.LogoAlt);
        SetBool(HomeContentAliases.Home.SidebarIsOpen, snapshot.Sidebar.IsOpen);
        Set(HomeContentAliases.Home.SidebarAdUrl, snapshot.Sidebar.AdUrl);
        Set(HomeContentAliases.Home.SidebarAdText, snapshot.Sidebar.AdText);
        Set(HomeContentAliases.Home.SidebarAdTextColor, snapshot.Sidebar.AdTextColor);
        Set(HomeContentAliases.Home.SidebarAdBackgroundColor, snapshot.Sidebar.AdBackgroundColor);
        Set(HomeContentAliases.Home.TopBannerMinHeight, snapshot.Main.TopBanner.MinHeight);

        home.SetValue(HomeContentAliases.Home.TopStories, Serialize(Blocks(snapshot.Main.TopStories.Cells.Select(cell =>
        {
            string elementAlias = cell.Kind switch
            {
                TopStoryCellKind.Hero => HomeContentAliases.TopStory.Hero,
                TopStoryCellKind.ImageCard => HomeContentAliases.TopStory.ImageCard,
                TopStoryCellKind.TextCard => HomeContentAliases.TopStory.TextCard,
                TopStoryCellKind.MoreNews => HomeContentAliases.TopStory.MoreNews,
                TopStoryCellKind.Advertise => HomeContentAliases.TopStory.Advertise,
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

        Set(HomeContentAliases.Home.CompanyNewsTitle, snapshot.Main.CompanyNews.Title);
        Set(HomeContentAliases.Home.CompanyNewsTitleUrl, snapshot.Main.CompanyNews.TitleUrl);
        home.SetValue(HomeContentAliases.Home.CompanyNewsSlides, Serialize(Blocks(snapshot.Main.CompanyNews.Slides.Select(slide =>
            (HomeContentAliases.CompanyNewsSlide.Alias, (IEnumerable<(string Alias, string Value)>)new[]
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

        Set(HomeContentAliases.Home.ReviewsTitle, snapshot.Main.Reviews.Title);
        Set(HomeContentAliases.Home.ReviewsTitleUrl, snapshot.Main.Reviews.TitleUrl);
        home.SetValue(HomeContentAliases.Home.ReviewsSlides, Serialize(Blocks(MapNewsCards(snapshot.Main.Reviews.Slides))));
        Set(HomeContentAliases.Home.ArticlesTitle, snapshot.Main.Articles.Title);
        Set(HomeContentAliases.Home.ArticlesTitleUrl, snapshot.Main.Articles.TitleUrl);
        home.SetValue(HomeContentAliases.Home.ArticlesSlides, Serialize(Blocks(MapNewsCards(snapshot.Main.Articles.Slides))));

        Set(HomeContentAliases.Home.VideosTitle, snapshot.Main.Videos.Title);
        Set(HomeContentAliases.Home.VideosTitleUrl, snapshot.Main.Videos.TitleUrl);
        Set(HomeContentAliases.Home.VideosTabs, string.Join("\n", snapshot.Main.Videos.Tabs.Select(tab => tab.Text)));
        home.SetValue(HomeContentAliases.Home.VideosSlides, Serialize(Blocks(snapshot.Main.Videos.Slides.Select(slide =>
            (HomeContentAliases.VideoSlide.Alias, (IEnumerable<(string Alias, string Value)>)new[]
            {
                ("title", slide.Title),
                ("linkUrl", slide.Url),
                ("imageUrl", slide.Image?.Url),
                ("imageAlt", slide.Image?.Alt),
                ("categoryText", slide.Category?.Text),
                ("categoryUrl", slide.Category?.Url),
                ("categoryIsMania", slide.Category?.IsMania == true ? "1" : "0")
            })))));

        Set(HomeContentAliases.Home.PlotsVerticalLabel, snapshot.Main.Plots.VerticalLabel);
        Set(HomeContentAliases.Home.PlotsTitle, snapshot.Main.Plots.Title);
        Set(HomeContentAliases.Home.PlotsImageUrl, snapshot.Main.Plots.Image?.Url);
        Set(HomeContentAliases.Home.PlotsImageAlt, snapshot.Main.Plots.Image?.Alt);
        Set(HomeContentAliases.Home.PlotsImageTitle, snapshot.Main.Plots.Image?.Title);
        Set(HomeContentAliases.Home.PlotsPartnerUrl, snapshot.Main.Plots.Partner?.Url);
        Set(HomeContentAliases.Home.PlotsPartnerLogoUrl, snapshot.Main.Plots.Partner?.LogoUrl);
        Set(HomeContentAliases.Home.PlotsPartnerBackgroundColor, snapshot.Main.Plots.Partner?.BackgroundColor);
        Set(HomeContentAliases.Home.PlotsFooterText, snapshot.Main.Plots.FooterText);
        Set(HomeContentAliases.Home.PlotsFooterUrl, snapshot.Main.Plots.FooterUrl);
        home.SetValue(HomeContentAliases.Home.PlotsLinks, Serialize(Blocks(snapshot.Main.Plots.Links.Select(link =>
            (HomeContentAliases.PlotLink.Alias, (IEnumerable<(string Alias, string Value)>)new[]
            {
                ("title", link.Title),
                ("linkUrl", link.Url)
            })))));

        home.SetValue(HomeContentAliases.Home.Tops, Serialize(Blocks(snapshot.Main.Tops.Sections.Select(topSection =>
        {
            BlockListValue items = Blocks(topSection.Items.Select(item =>
                (HomeContentAliases.TopItem.Alias, (IEnumerable<(string Alias, string Value)>)new[]
                {
                    ("title", item.Title),
                    ("linkUrl", item.Url)
                })));
            return (HomeContentAliases.TopSection.Alias, (IEnumerable<(string Alias, string Value)>)new[]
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
        Set(HomeContentAliases.Home.FooterSocialLinksTitle, social?.Title);
        home.SetValue(HomeContentAliases.Home.FooterSocialLinks, Serialize(Blocks(MapFooterLinks(social?.Links))));
        Set(HomeContentAliases.Home.FooterInfoLinksTitle, info?.Title);
        SetBool(HomeContentAliases.Home.FooterInfoLinksHideTitle, info?.TitleStyle?.Contains("opacity:0") == true);
        home.SetValue(HomeContentAliases.Home.FooterInfoLinks, Serialize(Blocks(MapFooterLinks(info?.Links))));
        Set(HomeContentAliases.Home.FooterContactLinksTitle, contacts?.Title);
        home.SetValue(HomeContentAliases.Home.FooterContactLinks, Serialize(Blocks(MapFooterLinks(contacts?.Links))));
        Set(HomeContentAliases.Home.FooterSubscribeTitle, snapshot.Footer.SubscribeTitle);
        Set(HomeContentAliases.Home.FooterEmailPlaceholder, snapshot.Footer.EmailPlaceholder);
        Set(HomeContentAliases.Home.FooterAboutText, snapshot.Footer.MiddleTextBlocks.ElementAtOrDefault(0));
        Set(HomeContentAliases.Home.FooterLegalText, snapshot.Footer.MiddleTextBlocks.ElementAtOrDefault(1));
        Set(HomeContentAliases.Home.FooterCopyrightStartYear, snapshot.Footer.CopyrightStartYear);
        Set(HomeContentAliases.Home.FooterCopyrightEndYear, snapshot.Footer.CopyrightEndYear);
        Set(HomeContentAliases.Home.FooterCopyrightOwner, snapshot.Footer.CopyrightOwner);
        Set(HomeContentAliases.Home.FooterAdvertiseText, snapshot.Footer.AdvertiseText);
        Set(HomeContentAliases.Home.FooterAdvertiseUrl, snapshot.Footer.AdvertiseUrl);
        Set(HomeContentAliases.Home.FooterAgeLabel, snapshot.Footer.AgeLabel);

        home.SetValue(HomeContentAliases.Home.MobileNavItems, Serialize(Blocks(snapshot.MobileNavigation.Items.Select(item =>
        {
            BlockListValue children = Blocks(item.Children.Select(child =>
                (HomeContentAliases.MobileNavChild.Alias, (IEnumerable<(string Alias, string Value)>)new[]
                {
                    ("text", child.Text),
                    ("linkUrl", child.Url)
                })));
            return (HomeContentAliases.MobileNavItem.Alias, (IEnumerable<(string Alias, string Value)>)new[]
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
            (HomeContentAliases.NewsCardSlide.Alias, (IEnumerable<(string Alias, string Value)>)new[]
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
            (HomeContentAliases.FooterLink.Alias, (IEnumerable<(string Alias, string Value)>)new[]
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
