using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Models;

[PublishedModel("platform")]
public sealed class Platform : PublishedContentModel
{
    private readonly IPublishedValueFallback _publishedValueFallback;

    public Platform(IPublishedContent content, IPublishedValueFallback publishedValueFallback)
        : base(content, publishedValueFallback)
    {
        _publishedValueFallback = publishedValueFallback;
    }

    public string Title => this.Value<string>(_publishedValueFallback, "title");
}

