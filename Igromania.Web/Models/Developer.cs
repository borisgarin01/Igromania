using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Models;

[PublishedModel("developer")]
public sealed class Developer : PublishedContentModel
{
    public Developer(IPublishedContent content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }
    public string Title => this.Value<string>("title");
}
