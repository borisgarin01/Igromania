using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Strings;

namespace Igromania.Web.Cms;

/// <summary>
/// Ensures that the base document types and their templates exist before the schema initializers extend them.
/// </summary>
public static class BaseContentTypeSeeder
{
    public static async Task<IContentType> EnsureAsync(
        IContentTypeService contentTypeService,
        ITemplateService templateService,
        IShortStringHelper shortStringHelper,
        string alias,
        string name,
        string templateName,
        string templateAlias)
    {
        ITemplate template = await templateService.GetAsync(templateAlias);
        if (template is null)
        {
            var templateResult = await templateService.CreateAsync(
                new Template(shortStringHelper, templateName, templateAlias),
                Constants.Security.SuperUserKey);
            if (templateResult.Success is false)
            {
                throw new InvalidOperationException(
                    $"Could not create template '{templateAlias}': {templateResult.Result}.");
            }

            template = templateResult.Result;
        }

        IContentType contentType = contentTypeService.Get(alias);
        if (contentType is null)
        {
            contentType = new ContentType(shortStringHelper, Constants.System.Root)
            {
                Key = Guid.NewGuid(),
                Alias = alias,
                Name = name,
                Icon = "icon-document",
                AllowedAsRoot = true
            };
            contentType.AllowedTemplates = new[] { template };
            contentType.SetDefaultTemplate(template);

            var createResult = await contentTypeService.CreateAsync(contentType, Constants.Security.SuperUserKey);
            if (createResult.Success is false)
            {
                throw new InvalidOperationException(
                    $"Could not create content type '{alias}': {createResult.Result}.");
            }

            return contentTypeService.Get(alias) ?? contentType;
        }

        var changed = false;
        var allowedTemplates = (contentType.AllowedTemplates ?? Enumerable.Empty<ITemplate>()).ToList();
        if (allowedTemplates.All(item => item.Id != template.Id))
        {
            allowedTemplates.Add(template);
            contentType.AllowedTemplates = allowedTemplates;
            changed = true;
        }

        if (contentType.DefaultTemplateId == 0)
        {
            contentType.SetDefaultTemplate(template);
            changed = true;
        }

        if (changed)
        {
            var updateResult = await contentTypeService.UpdateAsync(contentType, Constants.Security.SuperUserKey);
            if (updateResult.Success is false)
            {
                throw new InvalidOperationException(
                    $"Could not assign template '{templateAlias}' to content type '{alias}': {updateResult.Result}.");
            }
        }

        return contentType;
    }
}
