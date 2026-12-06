using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Extensions;

/// <summary>
/// Extension methods for reading Content Picker properties as strongly typed models.
/// </summary>
public static class ContentPickerExtensions
{
    /// <summary>
    /// Returns the items picked in the Content Picker property whose alias matches the calling member.
    /// </summary>
    /// <typeparam name="T">The strongly typed model of the picked content type.</typeparam>
    /// <param name="element">The published element (or content) that owns the property.</param>
    /// <param name="propertyAlias">
    /// The property alias. When omitted, the calling member name is used and camel-cased,
    /// so <c>Genres => this.Picked&lt;Genre&gt;()</c> reads the <c>genres</c> property.
    /// </param>
    /// <param name="culture">Optional culture for variant content.</param>
    /// <param name="fallback">Optional fallback strategy for variant content.</param>
    /// <returns>The picked items converted to <typeparamref name="T"/>; empty when nothing is picked.</returns>
    public static IEnumerable<T> Picked<T>(
        this IPublishedElement element,
        [CallerMemberName] string propertyAlias = null,
        string culture = null,
        Fallback fallback = default)
        where T : class, IPublishedElement
    {
        ArgumentNullException.ThrowIfNull(element);

        var alias = ToPropertyAlias(propertyAlias);
        var publishedValueFallback = StaticServiceProvider.Instance.GetRequiredService<IPublishedValueFallback>();

        var picked = element.Value<IEnumerable<IPublishedContent>>(
            publishedValueFallback,
            alias,
            culture,
            segment: null,
            fallback);

        return picked?.OfType<T>() ?? Enumerable.Empty<T>();
    }

    /// <summary>
    /// Converts a C# member name (<c>Genres</c>) to an Umbraco property alias (<c>genres</c>).
    /// </summary>
    private static string ToPropertyAlias(string memberName)
    {
        if (string.IsNullOrWhiteSpace(memberName))
        {
            throw new ArgumentException(
                "Cannot infer the property alias. Pass it explicitly, e.g. this.Picked<Genre>(\"genres\").",
                nameof(memberName));
        }

        return char.ToLowerInvariant(memberName[0]) + memberName.Substring(1);
    }
}
