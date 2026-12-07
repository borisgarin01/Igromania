using Igromania.Web.Extensions;
using System.Collections.Generic;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using Umbraco.Extensions;

namespace Igromania.Web.Models;

[PublishedModel("game")]
public sealed class Game : PublishedContentModel
{
    public Game(IPublishedContent content, IPublishedValueFallback publishedValueFallback) : base(content, publishedValueFallback)
    {
    }

    public string Title => this.Value<string>("title");

    // The "image" property is edited with the Image Cropper editor, so the stored
    // value is an ImageCropperValue (src + crops), not a MediaWithCrops reference.
    public string Image => this.Value<MediaWithCrops>("image")?.Url();

    public string Description => this.Value<string>("description");
    public IEnumerable<Developer> Developers => this.Picked<Developer>("developers");
    public IEnumerable<Genre> Genres => this.Picked<Genre>("genres");
    public IEnumerable<Platform> Platforms => this.Picked<Platform>("platforms");
    public IEnumerable<Publisher> Publishers => this.Picked<Publisher>("publishers");
}
