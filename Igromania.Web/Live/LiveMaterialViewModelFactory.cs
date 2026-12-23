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

public sealed class LiveMaterialViewModelFactory
{
    private static readonly string[] Months =
    {
        "января", "февраля", "марта", "апреля", "мая", "июня",
        "июля", "августа", "сентября", "октября", "ноября", "декабря"
    };

    private readonly HomeViewModelFactory _homeViewModelFactory;
    private readonly IPublishedContentQuery _contentQuery;

    public LiveMaterialViewModelFactory(
        HomeViewModelFactory homeViewModelFactory,
        IPublishedContentQuery contentQuery)
    {
        _homeViewModelFactory = homeViewModelFactory;
        _contentQuery = contentQuery;
    }

    public LiveMaterialViewModel Create(LiveMaterial material, string kind)
    {
        IPublishedContent home = _contentQuery.ContentAtRoot()
            .FirstOrDefault(item => item.ContentType.Alias == HomeContentAliases.HomePageContentType);
        HomeViewModel site = home is null
            ? _homeViewModelFactory.CreateFromSnapshot()
            : _homeViewModelFactory.Create(home);

        string title = material.Title ?? string.Empty;
        string description = material.Metadata?.Description ?? string.Empty;
        string cover = material.Pic?.Origin ?? string.Empty;
        string path = $"/{kind}/{material.Id}/{material.Slug}/";

        HeadViewModel head = site.Head;
        head.Title = $"{title} — Игромания";
        head.Description = description;
        head.OgTitle = title;
        head.OgDescription = description;
        head.OgImage = cover;
        head.OgUrl = path;
        head.CanonicalUrl = path;
        head.OgType = "article";

        return new LiveMaterialViewModel
        {
            Head = head,
            Header = site.Header,
            Sidebar = site.Sidebar,
            Footer = site.Footer,
            MobileNavigation = site.MobileNavigation,
            Title = title,
            DateText = FormatDate(material.Pubdate),
            Author = material.Author?.Name ?? string.Empty,
            ContentTypeLabel = kind switch
            {
                "news" => "Новость",
                "review" => "Обзор",
                _ => "Статья"
            },
            Description = description,
            CoverImageUrl = cover,
            CoverImageAlt = material.PicDescription ?? title,
            BodyHtml = LiveBodyHtmlRenderer.Render(material),
            Url = path,
            Tags = (material.Tags ?? new List<LiveTag>())
                .Select(tag => tag.Name)
                .Where(name => string.IsNullOrWhiteSpace(name) is false)
                .ToList()
        };
    }

    private static string FormatDate(string value)
    {
        if (DateTimeOffset.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTimeOffset date) is false)
        {
            return string.Empty;
        }

        return $"{date.Day:00} {Months[date.Month - 1]} {date.Year}";
    }
}
