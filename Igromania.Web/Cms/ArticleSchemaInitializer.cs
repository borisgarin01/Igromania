using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Strings;

namespace Igromania.Web.Cms;

public sealed class ArticleSchemaInitializer : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ArticleSchemaInitializer> _logger;

    public ArticleSchemaInitializer(IServiceScopeFactory scopeFactory, ILogger<ArticleSchemaInitializer> logger)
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
            IDataTypeService dataTypeService = services.GetRequiredService<IDataTypeService>();
            IShortStringHelper shortStringHelper = services.GetRequiredService<IShortStringHelper>();
            IContentService contentService = services.GetRequiredService<IContentService>();
            IWebHostEnvironment environment = services.GetRequiredService<IWebHostEnvironment>();
            ITemplateService templateService = services.GetRequiredService<ITemplateService>();

            IContentType articleType = await BaseContentTypeSeeder.EnsureAsync(
                contentTypeService,
                templateService,
                shortStringHelper,
                ArticleContentAliases.ContentType,
                "Article",
                "Article",
                "article");

            IDataType text = await GetDataTypeAsync(dataTypeService, "Textstring", Constants.PropertyEditors.Aliases.TextBox);
            IDataType textArea = await GetDataTypeAsync(dataTypeService, "Textarea", Constants.PropertyEditors.Aliases.TextArea);
            IDataType richText = await GetDataTypeAsync(dataTypeService, "Richtext editor", Constants.PropertyEditors.Aliases.RichText);

            var addedProperties = false;
            void AddProperties(params (string Alias, string Name, IDataType DataType)[] properties)
            {
                for (var index = 0; index < properties.Length; index++)
                {
                    (string alias, string name, IDataType dataType) = properties[index];
                    if (articleType.PropertyTypeExists(alias))
                    {
                        continue;
                    }

                    var propertyType = new PropertyType(shortStringHelper, dataType)
                    {
                        Key = Guid.NewGuid(),
                        Alias = alias,
                        Name = name,
                        SortOrder = index
                    };

                    if (articleType.AddPropertyType(propertyType, "article", "Article") is false)
                    {
                        throw new InvalidOperationException($"Could not add property '{alias}' to content type '{articleType.Alias}'.");
                    }

                    addedProperties = true;
                }
            }

            AddProperties(
                (ArticleContentAliases.Title, "Title", text),
                (ArticleContentAliases.Text, "Text", textArea),
                (ArticleContentAliases.MaterialId, "Material ID", text),
                (ArticleContentAliases.ArticleSlug, "Article URL slug", text),
                (ArticleContentAliases.ArticleDate, "Article date", text),
                (ArticleContentAliases.Category, "Category", text),
                (ArticleContentAliases.CategoryUrl, "Category URL", text),
                (ArticleContentAliases.Author, "Author", text),
                (ArticleContentAliases.AuthorUrl, "Author URL", text),
                (ArticleContentAliases.Tags, "Tags", await GetDataTypeAsync(dataTypeService, "Tags", "Umbraco.Tags")),
                (ArticleContentAliases.Description, "Description", textArea),
                (ArticleContentAliases.CoverImageUrl, "Cover image URL", text),
                (ArticleContentAliases.CoverImageAlt, "Cover image alt", text),
                (ArticleContentAliases.CoverCaption, "Cover caption", text),
                (ArticleContentAliases.Body, "Body", richText),
                (ArticleContentAliases.RelatedLinks, "Related links (Title|URL per line)", textArea),
                (ArticleContentAliases.RelatedAllUrl, "Related all URL", text));

            var requiresSchemaUpdate = addedProperties;
            foreach (string legacyAlias in new[] { "image", "articleCategory" })
            {
                IPropertyType legacyProperty = articleType.PropertyTypes.FirstOrDefault(
                    property => property.Alias == legacyAlias);
                if (legacyProperty is not null && legacyProperty.Mandatory)
                {
                    legacyProperty.Mandatory = false;
                    requiresSchemaUpdate = true;
                }
            }

            if (requiresSchemaUpdate)
            {
                var updateResult = await contentTypeService.UpdateAsync(articleType, Constants.Security.SuperUserKey);
                if (updateResult.Success is false)
                {
                    throw new InvalidOperationException($"Could not update content type '{articleType.Alias}': {updateResult.Result}");
                }
            }

            LinkedContentSeeder.Seed(
                contentService,
                contentTypeService,
                environment,
                ContentKind.Article,
                _logger);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not initialize the article schema or linked content.");
        }
    }

    private static async Task<IDataType> GetDataTypeAsync(IDataTypeService dataTypeService, string name, string editorAlias)
    {
        IDataType dataType = await dataTypeService.GetAsync(name);
        if (dataType is not null)
        {
            return dataType;
        }

        dataType = (await dataTypeService.GetByEditorAliasAsync(editorAlias)).FirstOrDefault();
        return dataType ?? throw new InvalidOperationException($"Data type '{name}' ({editorAlias}) was not found.");
    }
}
