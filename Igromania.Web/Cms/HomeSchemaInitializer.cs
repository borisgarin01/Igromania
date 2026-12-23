using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Igromania.Web.ViewModels.Home;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace Igromania.Web.Cms;

public sealed class HomeSchemaInitializer : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<HomeSchemaInitializer> _logger;

    public HomeSchemaInitializer(IServiceScopeFactory scopeFactory, ILogger<HomeSchemaInitializer> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            using IServiceScope scope = _scopeFactory.CreateScope();
            IServiceProvider services = scope.ServiceProvider;

            IContentTypeService contentTypeService = services.GetRequiredService<IContentTypeService>();
            ITemplateService templateService = services.GetRequiredService<ITemplateService>();
            IShortStringHelper shortStringHelper = services.GetRequiredService<IShortStringHelper>();

            await BaseContentTypeSeeder.EnsureAsync(
                contentTypeService,
                templateService,
                shortStringHelper,
                HomeContentAliases.HomePageContentType,
                "Home page",
                "Home",
                "home");

            var context = new SchemaContext(
                contentTypeService,
                services.GetRequiredService<IDataTypeService>(),
                services.GetRequiredService<PropertyEditorCollection>(),
                services.GetRequiredService<IConfigurationEditorJsonSerializer>(),
                shortStringHelper);

            await EnsureSchemaAsync(context);
            await SeedAsync(services, context, _logger);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not initialize the editable home page component schema.");
        }
    }

    private static async Task EnsureSchemaAsync(SchemaContext context)
    {
        IDataType text = await GetBuiltInDataTypeAsync(context, "Textstring", Constants.PropertyEditors.Aliases.TextBox);
        IDataType textArea = await GetBuiltInDataTypeAsync(context, "Textarea", Constants.PropertyEditors.Aliases.TextArea);
        IDataType trueFalse = await GetBuiltInDataTypeAsync(context, "True/false", "Umbraco.TrueFalse");
        IDataType richText = await GetBuiltInDataTypeAsync(context, "Richtext editor", Constants.PropertyEditors.Aliases.RichText);

        IContentType hero = await EnsureElementTypeAsync(context, HomeTopStoryAliases.Hero, "Home top story: hero", new[]
        {
            ("title", "Title", text),
            ("linkUrl", "Link URL", text),
            ("imageUrl", "Image URL", text),
            ("imageAlt", "Image alt", text),
            ("categoryText", "Category text", text),
            ("categoryUrl", "Category URL", text),
            ("categoryIsMania", "Category uses isMania class", trueFalse)
        });
        IContentType imageCard = await EnsureElementTypeAsync(context, HomeTopStoryAliases.ImageCard, "Home top story: image card", new[]
        {
            ("title", "Title", text),
            ("linkUrl", "Link URL", text),
            ("imageUrl", "Image URL", text),
            ("imageAlt", "Image alt", text),
            ("categoryText", "Category text", text),
            ("categoryUrl", "Category URL", text),
            ("categoryIsMania", "Category uses isMania class", trueFalse)
        });
        IContentType textCard = await EnsureElementTypeAsync(context, HomeTopStoryAliases.TextCard, "Home top story: text card", new[]
        {
            ("title", "Title", text),
            ("linkUrl", "Link URL", text),
            ("excerpt", "Excerpt", textArea),
            ("categoryText", "Category text", text),
            ("categoryUrl", "Category URL", text),
            ("categoryIsMania", "Category uses isMania class", trueFalse)
        });
        IContentType moreNews = await EnsureElementTypeAsync(context, HomeTopStoryAliases.MoreNews, "Home top story: more news", new[]
        {
            ("ageLabel", "Age label", text),
            ("actionText", "Action text", text),
            ("actionUrl", "Action URL", text)
        });
        IContentType advertise = await EnsureElementTypeAsync(context, HomeTopStoryAliases.Advertise, "Home top story: advertise", new[]
        {
            ("actionText", "Action text", text),
            ("actionUrl", "Action URL", text)
        });

        IDataType topStories = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.TopStories,
            new[] { hero, imageCard, textCard, moreNews, advertise });

        IContentType companySlide = await EnsureElementTypeAsync(context, HomeCompanyNewsSlideAliases.Alias, "Home company news slide", new[]
        {
            ("companyName", "Company name", text),
            ("title", "Title", text),
            ("linkUrl", "Link URL", text),
            ("imageUrl", "Image URL", text),
            ("imageAlt", "Image alt", text),
            ("categoryText", "Category text", text),
            ("categoryUrl", "Category URL", text),
            ("categoryIsMania", "Category uses isMania class", trueFalse)
        });
        IDataType companySlides = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.CompanyNewsSlides, new[] { companySlide });

        IContentType newsSlide = await EnsureElementTypeAsync(context, HomeNewsCardSlideAliases.Alias, "Home news card slide", new[]
        {
            ("title", "Title", text),
            ("linkUrl", "Link URL", text),
            ("imageUrl", "Image URL", text),
            ("imageAlt", "Image alt", text),
            ("rating", "Rating", text),
            ("ratingColor", "Rating background color", text),
            ("categoryText", "Category text", text),
            ("categoryUrl", "Category URL", text),
            ("categoryIsMania", "Category uses isMania class", trueFalse)
        });
        IDataType newsSlides = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.NewsCardSlides, new[] { newsSlide });

        IContentType videoSlide = await EnsureElementTypeAsync(context, HomeVideoSlideAliases.Alias, "Home video slide", new[]
        {
            ("title", "Title", text),
            ("linkUrl", "Link URL", text),
            ("imageUrl", "Image URL", text),
            ("imageAlt", "Image alt", text),
            ("categoryText", "Category text", text),
            ("categoryUrl", "Category URL", text),
            ("categoryIsMania", "Category uses isMania class", trueFalse)
        });
        IDataType videoSlides = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.VideoSlides, new[] { videoSlide });

        IContentType plotLink = await EnsureElementTypeAsync(context, HomePlotLinkAliases.Alias, "Home plot link", new[]
        {
            ("title", "Title", text),
            ("linkUrl", "Link URL", text)
        });
        IDataType plotLinks = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.PlotLinks, new[] { plotLink });

        IContentType topItem = await EnsureElementTypeAsync(context, HomeTopItemAliases.Alias, "Home top item", new[]
        {
            ("title", "Title", text),
            ("linkUrl", "Link URL", text)
        });
        IDataType topItems = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.TopItems, new[] { topItem });
        IContentType topSection = await EnsureElementTypeAsync(context, HomeTopSectionAliases.Alias, "Home top section", new[]
        {
            ("tag", "Tag", text),
            ("tagUrl", "Tag URL", text),
            ("footerText", "Footer text", text),
            ("footerUrl", "Footer URL", text),
            ("items", "Items", topItems)
        });
        IDataType topSections = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.TopSections, new[] { topSection });

        IContentType footerLink = await EnsureElementTypeAsync(context, HomeFooterLinkAliases.Alias, "Home footer link", new[]
        {
            ("text", "Text", text),
            ("linkUrl", "Link URL", text),
            ("target", "Target", text),
            ("prefix", "Prefix", text),
            ("isDesktopHidden", "Hidden on desktop", trueFalse)
        });
        IDataType footerLinks = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.FooterLinks, new[] { footerLink });

        IContentType mobileNavChild = await EnsureElementTypeAsync(context, HomeMobileNavChildAliases.Alias, "Home mobile navigation child", new[]
        {
            ("text", "Text", text),
            ("linkUrl", "Link URL", text)
        });
        IDataType mobileNavChildren = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.MobileNavChildren, new[] { mobileNavChild });
        IContentType mobileNavItem = await EnsureElementTypeAsync(context, HomeMobileNavItemAliases.Alias, "Home mobile navigation item", new[]
        {
            ("text", "Text", text),
            ("linkUrl", "Link URL", text),
            ("isActive", "Is active", trueFalse),
            ("hasChevron", "Show chevron", trueFalse),
            ("children", "Children", mobileNavChildren)
        });
        IDataType mobileNavItems = await EnsureBlockListDataTypeAsync(context, HomeDataTypesAliases.MobileNavItems, new[] { mobileNavItem });

        IDataType textBox = text;
        IDataType textAreaBox = textArea;
        IContentType home = context.ContentTypeService.Get(HomeContentAliases.HomePageContentType)
            ?? throw new InvalidOperationException($"Content type '{HomeContentAliases.HomePageContentType}' was not found.");

        var addedProperties = false;
        void AddGroupProperties(string groupAlias, string groupName, params (string Alias, string Name, IDataType DataType)[] properties)
        {
            for (var index = 0; index < properties.Length; index++)
            {
                (string alias, string name, IDataType dataType) = properties[index];
                if (home.PropertyTypeExists(alias))
                {
                    continue;
                }

                var propertyType = new PropertyType(context.ShortStringHelper, dataType)
                {
                    Key = Guid.NewGuid(),
                    Alias = alias,
                    Name = name,
                    SortOrder = index
                };

                if (home.AddPropertyType(propertyType, groupAlias, groupName) is false)
                {
                    throw new InvalidOperationException($"Could not add property '{alias}' to content type '{home.Alias}'.");
                }

                addedProperties = true;
            }
        }

        AddGroupProperties("head", "Head",
            ("pageTitle", "Page title", textBox),
            ("metaDescription", "Meta description", textAreaBox),
            ("ogTitle", "OG title", textBox),
            ("ogDescription", "OG description", textAreaBox),
            ("ogImage", "OG image URL", textBox),
            ("ogUrl", "OG URL", textBox),
            ("ogLocale", "OG locale", textBox),
            ("ogSiteName", "OG site name", textBox),
            ("ogType", "OG type", textBox),
            ("canonicalUrl", "Canonical URL", textBox),
            ("themeColor", "Theme color", textBox),
            ("appleTitle", "Apple title", textBox),
            ("robots", "Robots", textBox));

        AddGroupProperties("header", "Header",
            ("headerLogoUrl", "Logo URL", textBox),
            ("headerLogoWidth", "Logo width", textBox),
            ("headerLogoHeight", "Logo height", textBox),
            ("headerLogoAlt", "Logo alt", textBox),
            ("sidebarIsOpen", "Sidebar is open", trueFalse),
            ("sidebarAdUrl", "Sidebar ad URL", textBox),
            ("sidebarAdText", "Sidebar ad text", textBox),
            ("sidebarAdTextColor", "Sidebar ad text color", textBox),
            ("sidebarAdBackgroundColor", "Sidebar ad background color", textBox),
            ("topBannerMinHeight", "Top banner min height", textBox));

        AddGroupProperties("topStories", "Top stories",
            ("topStories", "Top stories cells", topStories));

        AddGroupProperties("companyNews", "Company news",
            ("companyNewsTitle", "Title", textBox),
            ("companyNewsTitleUrl", "Title URL", textBox),
            ("companyNewsSlides", "Slides", companySlides));

        AddGroupProperties("reviews", "Reviews",
            ("reviewsTitle", "Title", textBox),
            ("reviewsTitleUrl", "Title URL", textBox),
            ("reviewsSlides", "Slides", newsSlides));

        AddGroupProperties("articles", "Articles",
            ("articlesTitle", "Title", textBox),
            ("articlesTitleUrl", "Title URL", textBox),
            ("articlesSlides", "Slides", newsSlides));

        AddGroupProperties("videos", "Videos",
            ("videosTitle", "Title", textBox),
            ("videosTitleUrl", "Title URL", textBox),
            ("videosTabs", "Tabs (one per line)", textAreaBox),
            ("videosSlides", "Slides", videoSlides));

        AddGroupProperties("plots", "Plots",
            ("plotsVerticalLabel", "Vertical label", textBox),
            ("plotsTitle", "Title", textBox),
            ("plotsImageUrl", "Image URL", textBox),
            ("plotsImageAlt", "Image alt", textBox),
            ("plotsImageTitle", "Image title", textBox),
            ("plotsPartnerUrl", "Partner URL", textBox),
            ("plotsPartnerLogoUrl", "Partner logo URL", textBox),
            ("plotsPartnerBackgroundColor", "Partner background color", textBox),
            ("plotsFooterText", "Footer text", textBox),
            ("plotsFooterUrl", "Footer URL", textBox),
            ("plotsLinks", "Links", plotLinks));

        AddGroupProperties("tops", "Tops",
            ("tops", "Top sections", topSections));

        AddGroupProperties("footer", "Footer",
            ("footerSocialLinksTitle", "Social group title", textBox),
            ("footerSocialLinks", "Social links", footerLinks),
            ("footerInfoLinksTitle", "Info group title", textBox),
            ("footerInfoLinks", "Info links", footerLinks),
            ("footerInfoLinksHideTitle", "Hide info group title", trueFalse),
            ("footerContactLinksTitle", "Contacts group title", textBox),
            ("footerContactLinks", "Contact links", footerLinks),
            ("footerSubscribeTitle", "Subscribe title", textBox),
            ("footerEmailPlaceholder", "Email placeholder", textBox),
            ("footerAboutText", "About text", richText),
            ("footerLegalText", "Legal text", richText),
            ("footerCopyrightStartYear", "Copyright start year", textBox),
            ("footerCopyrightEndYear", "Copyright end year", textBox),
            ("footerCopyrightOwner", "Copyright owner", textBox),
            ("footerAdvertiseText", "Advertise link text", textBox),
            ("footerAdvertiseUrl", "Advertise link URL", textBox),
            ("footerAgeLabel", "Age label", textBox));

        AddGroupProperties("mobileNavigation", "Mobile navigation",
            ("mobileNavItems", "Navigation items", mobileNavItems));

        AddGroupProperties("system", "System",
            (HomeContentAliases.ComponentsInitialized, "Components initialized", trueFalse));

        if (addedProperties)
        {
            var result = await context.ContentTypeService.UpdateAsync(home, Constants.Security.SuperUserKey);
            if (result.Success is false)
            {
                throw new InvalidOperationException($"Could not update content type '{home.Alias}': {result.Result}");
            }
        }
    }

    private static async Task<IDataType> GetBuiltInDataTypeAsync(SchemaContext context, string name, string editorAlias)
    {
        IDataType dataType = await context.DataTypeService.GetAsync(name);
        if (dataType is not null)
        {
            return dataType;
        }

        dataType = (await context.DataTypeService.GetByEditorAliasAsync(editorAlias)).FirstOrDefault();
        return dataType ?? throw new InvalidOperationException($"Data type '{name}' ({editorAlias}) was not found.");
    }

    private static async Task<IContentType> EnsureElementTypeAsync(
        SchemaContext context,
        string alias,
        string name,
        (string Alias, string Name, IDataType DataType)[] properties)
    {
        IContentType contentType = context.ContentTypeService.Get(alias);
        var isNew = contentType is null;
        if (contentType is null)
        {
            contentType = new ContentType(context.ShortStringHelper, Constants.System.Root)
            {
                Key = Guid.NewGuid(),
                Alias = alias,
                Name = name,
                Icon = "icon-document",
                Description = "Home page component block.",
                IsElement = true,
                AllowedInLibrary = true,
                AllowedAsRoot = false
            };
        }

        var changed = false;
        for (var index = 0; index < properties.Length; index++)
        {
            (string propAlias, string propName, IDataType dataType) = properties[index];
            if (contentType.PropertyTypeExists(propAlias))
            {
                continue;
            }

            var propertyType = new PropertyType(context.ShortStringHelper, dataType)
            {
                Key = Guid.NewGuid(),
                Alias = propAlias,
                Name = propName,
                SortOrder = index
            };

            if (contentType.AddPropertyType(propertyType, "content", "Content") is false)
            {
                throw new InvalidOperationException($"Could not add property '{propAlias}' to element type '{alias}'.");
            }

            changed = true;
        }

        if (isNew)
        {
            var result = await context.ContentTypeService.CreateAsync(contentType, Constants.Security.SuperUserKey);
            if (result.Success is false)
            {
                throw new InvalidOperationException($"Could not create element type '{alias}': {result.Result}");
            }
        }
        else if (changed)
        {
            var result = await context.ContentTypeService.UpdateAsync(contentType, Constants.Security.SuperUserKey);
            if (result.Success is false)
            {
                throw new InvalidOperationException($"Could not update element type '{alias}': {result.Result}");
            }
        }

        return context.ContentTypeService.Get(alias) ?? contentType;
    }

    private static async Task<IDataType> EnsureBlockListDataTypeAsync(SchemaContext context, string name, IEnumerable<IContentType> elementTypes)
    {
        IDataType existing = await context.DataTypeService.GetAsync(name);
        if (existing is not null)
        {
            return existing;
        }

        IDataEditor editor = context.PropertyEditors.FirstOrDefault(editor => editor.Alias == "Umbraco.BlockList")
            ?? throw new InvalidOperationException("The Block List property editor is not registered.");

        var blocks = elementTypes
            .Select(elementType => (object)new Dictionary<string, object>
            {
                ["contentElementTypeKey"] = elementType.Key,
                ["settingsElementTypeKey"] = null,
                ["label"] = elementType.Name
            })
            .ToArray();

        var dataType = new DataType(editor, context.ConfigurationSerializer)
        {
            Key = Guid.NewGuid(),
            Name = name,
            EditorUiAlias = "Umb.PropertyEditorUi.BlockList",
            DatabaseType = ValueStorageType.Ntext,
            ConfigurationData = new Dictionary<string, object>
            {
                ["blocks"] = blocks,
                ["validationLimit"] = new Dictionary<string, object> { ["min"] = null, ["max"] = null },
                ["useSingleBlockMode"] = false
            }
        };

        var result = await context.DataTypeService.CreateAsync(dataType, Constants.Security.SuperUserKey);
        if (result.Success is false)
        {
            throw new InvalidOperationException($"Could not create data type '{name}': {result.Result}");
        }

        return result.Result;
    }

    private static async Task SeedAsync(IServiceProvider services, SchemaContext context, ILogger logger)
    {
        IContentService contentService = services.GetRequiredService<IContentService>();
        IJsonSerializer jsonSerializer = services.GetRequiredService<IJsonSerializer>();
        IWebHostEnvironment environment = services.GetRequiredService<IWebHostEnvironment>();

        IContent home = contentService.GetRootContent()
            .FirstOrDefault(content => content.ContentType.Alias == HomeContentAliases.HomePageContentType);
        if (home is null)
        {
            IContentType homeType = context.ContentTypeService.Get(HomeContentAliases.HomePageContentType)
                ?? throw new InvalidOperationException(
                    $"Content type '{HomeContentAliases.HomePageContentType}' was not found.");

#pragma warning disable CS0618 // SuperUserId is obsolete in favor of SuperUserKey, but IContentService.Create accepts an int user id.
            home = contentService.Create("Home", Constants.System.Root, homeType, Constants.Security.SuperUserId);
#pragma warning restore CS0618
            home.TemplateId = homeType.DefaultTemplateId;
            contentService.Save(home);
        }

        await SiteDomainSeeder.EnsureAsync(services, home, logger);

        if (home.GetValue<string>(HomeContentAliases.ComponentsInitialized) == "1")
        {
            return;
        }

        string dataPath = System.IO.Path.Combine(environment.ContentRootPath, "App_Data", "home-data.json");
        var options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter(System.Text.Json.JsonNamingPolicy.CamelCase) }
        };
        HomeViewModel snapshot = System.Text.Json.JsonSerializer.Deserialize<HomeViewModel>(
            System.IO.File.ReadAllText(dataPath), options)
            ?? throw new InvalidOperationException($"Could not read '{dataPath}'.");

        HomeContentWriter.Apply(snapshot, home, context.ContentTypeService, jsonSerializer);

        home.SetValue(HomeContentAliases.ComponentsInitialized, "1");

        contentService.Save(home);
        var publishResult = contentService.Publish(home, new[] { "*" });
        if (publishResult.Success is false)
        {
            throw new InvalidOperationException($"Could not publish the seeded home page: {publishResult.Result}");
        }
    }
}
