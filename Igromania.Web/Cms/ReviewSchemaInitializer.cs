using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Igromania.Web.ViewModels.Review;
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

public sealed class ReviewSchemaComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, ReviewSchemaInitializer>();
    }
}

public sealed class ReviewSchemaInitializer : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReviewSchemaInitializer> _logger;

    public ReviewSchemaInitializer(IServiceScopeFactory scopeFactory, ILogger<ReviewSchemaInitializer> logger)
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

            IContentType reviewType = contentTypeService.Get(ReviewContentAliases.ContentType);
            if (reviewType is null)
            {
                throw new InvalidOperationException($"Content type '{ReviewContentAliases.ContentType}' was not found.");
            }

            IDataType text = await GetDataTypeAsync(dataTypeService, "Textstring", Constants.PropertyEditors.Aliases.TextBox);
            IDataType textArea = await GetDataTypeAsync(dataTypeService, "Textarea", Constants.PropertyEditors.Aliases.TextArea);
            IDataType richText = await GetDataTypeAsync(dataTypeService, "Richtext editor", Constants.PropertyEditors.Aliases.RichText);
            IDataType tags = await GetDataTypeAsync(dataTypeService, "Tags", "Umbraco.Tags");

            var addedProperties = false;
            void AddProperties(params (string Alias, string Name, IDataType DataType)[] properties)
            {
                for (var index = 0; index < properties.Length; index++)
                {
                    (string alias, string name, IDataType dataType) = properties[index];
                    if (reviewType.PropertyTypeExists(alias))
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

                    if (reviewType.AddPropertyType(propertyType, "review", "Review") is false)
                    {
                        throw new InvalidOperationException($"Could not add property '{alias}' to content type '{reviewType.Alias}'.");
                    }

                    addedProperties = true;
                }
            }

            AddProperties(
                (ReviewContentAliases.MaterialId, "Material ID", text),
                (ReviewContentAliases.ReviewSlug, "Review URL slug", text),
                (ReviewContentAliases.ReviewDate, "Review date", text),
                (ReviewContentAliases.Author, "Author", text),
                (ReviewContentAliases.AuthorUrl, "Author URL", text),
                (ReviewContentAliases.Tags, "Tags", tags),
                (ReviewContentAliases.GameTitle, "Game title", text),
                (ReviewContentAliases.GameCoverUrl, "Game cover URL", text),
                (ReviewContentAliases.GameCoverAlt, "Game cover alt", text),
                (ReviewContentAliases.CoverImageUrl, "Cover image URL", text),
                (ReviewContentAliases.CoverImageAlt, "Cover image alt", text),
                (ReviewContentAliases.CoverCaption, "Cover caption", text),
                (ReviewContentAliases.Rating, "Igromania rating", text),
                (ReviewContentAliases.RatingColor, "Igromania rating color", text),
                (ReviewContentAliases.UserRating, "User rating", text),
                (ReviewContentAliases.UserRatingColor, "User rating color", text),
                (ReviewContentAliases.Body, "Body", richText),
                (ReviewContentAliases.Verdict, "Verdict", textArea),
                (ReviewContentAliases.Pros, "Pros (one per line)", textArea),
                (ReviewContentAliases.Cons, "Cons (one per line)", textArea),
                (ReviewContentAliases.HowWePlayed, "How we played (one per line)", textArea),
                (ReviewContentAliases.Localization, "Localization", textArea),
                (ReviewContentAliases.RelatedLinks, "Related links (Title|URL per line)", textArea),
                (ReviewContentAliases.RelatedAllUrl, "Related all URL", text));

            if (addedProperties)
            {
                var updateResult = await contentTypeService.UpdateAsync(reviewType, Constants.Security.SuperUserKey);
                if (updateResult.Success is false)
                {
                    throw new InvalidOperationException($"Could not update content type '{reviewType.Alias}': {updateResult.Result}");
                }
            }

            LinkedContentSeeder.Seed(
                contentService,
                contentTypeService,
                environment,
                LinkedContentSeeder.ContentKind.Review,
                _logger);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not initialize the review page schema or sample review.");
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
