using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Models;

[PublishedModel("genre")]
public sealed class Genre : PublishedContentModel
{
    private readonly IPublishedValueFallback _publishedValueFallback;

    public Genre(IPublishedContent content, IPublishedValueFallback publishedValueFallback)
        : base(content, publishedValueFallback)
    {
        _publishedValueFallback = publishedValueFallback;
    }

    public string Title => this.Value<string>(_publishedValueFallback, "title");
}
