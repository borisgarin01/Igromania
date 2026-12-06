using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Models;

[PublishedModel("publisher")]
public sealed class Publisher : PublishedContentModel
{
    private readonly IPublishedValueFallback _publishedValueFallback;

    public Publisher(IPublishedContent content, IPublishedValueFallback publishedValueFallback)
        : base(content, publishedValueFallback)
    {
        _publishedValueFallback = publishedValueFallback;
    }

    public string Title => this.Value<string>(_publishedValueFallback, "title");
}
