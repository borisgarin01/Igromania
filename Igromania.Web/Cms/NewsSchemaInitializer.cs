using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Igromania.Web.ViewModels.News;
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
using Umbraco.Extensions;

namespace Igromania.Web.Cms;

public sealed class NewsSchemaComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, NewsSchemaInitializer>();
    }
}

public sealed class NewsSchemaInitializer : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NewsSchemaInitializer> _logger;

    public NewsSchemaInitializer(IServiceScopeFactory scopeFactory, ILogger<NewsSchemaInitializer> logger)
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

            IContentType newsType = contentTypeService.Get(NewsContentAliases.ContentType);
            if (newsType is null)
            {
                throw new InvalidOperationException($"Content type '{NewsContentAliases.ContentType}' was not found.");
            }

            IDataType text = await GetDataTypeAsync(dataTypeService, "Textstring", Constants.PropertyEditors.Aliases.TextBox);
            IDataType textArea = await GetDataTypeAsync(dataTypeService, "Textarea", Constants.PropertyEditors.Aliases.TextArea);
            IDataType richText = await GetDataTypeAsync(dataTypeService, "Richtext editor", Constants.PropertyEditors.Aliases.RichText);

            var addedProperties = false;
            void AddProperties(params (string Alias, string Name, IDataType DataType)[] properties)
            {
                for (var index = 0; index < properties.Length; index++)
                {
                    (string alias, string name, IDataType dataType) = properties[index];
                    if (newsType.PropertyTypeExists(alias))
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

                    if (newsType.AddPropertyType(propertyType, "news", "News") is false)
                    {
                        throw new InvalidOperationException($"Could not add property '{alias}' to content type '{newsType.Alias}'.");
                    }

                    addedProperties = true;
                }
            }

            AddProperties(
                (NewsContentAliases.MaterialId, "Material ID", text),
                (NewsContentAliases.NewsSlug, "News URL slug", text),
                (NewsContentAliases.NewsDate, "News date", text),
                (NewsContentAliases.Category, "Category", text),
                (NewsContentAliases.CategoryUrl, "Category URL", text),
                (NewsContentAliases.Author, "Author", text),
                (NewsContentAliases.AuthorUrl, "Author URL", text),
                (NewsContentAliases.CoverImageUrl, "Cover image URL", text),
                (NewsContentAliases.CoverImageAlt, "Cover image alt", text),
                (NewsContentAliases.CoverCaption, "Cover caption", text),
                (NewsContentAliases.Body, "Body", richText),
                (NewsContentAliases.RelatedLinks, "Related links (Title|URL per line)", textArea),
                (NewsContentAliases.RelatedAllUrl, "Related all URL", text));

            if (addedProperties)
            {
                var updateResult = await contentTypeService.UpdateAsync(newsType, Constants.Security.SuperUserKey);
                if (updateResult.Success is false)
                {
                    throw new InvalidOperationException($"Could not update content type '{newsType.Alias}': {updateResult.Result}");
                }
            }

            LinkedContentSeeder.Seed(
                contentService,
                contentTypeService,
                environment,
                LinkedContentSeeder.ContentKind.News,
                _logger);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not initialize the news page schema or sample news.");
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
