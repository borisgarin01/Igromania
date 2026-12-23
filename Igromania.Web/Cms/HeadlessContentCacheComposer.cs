using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Notifications;

namespace Igromania.Web.Cms;

/// <summary>
/// Invalidates the cached headless content lists whenever published content changes.
/// </summary>
public sealed class HeadlessContentCacheComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.AddNotificationHandler<ContentPublishedNotification, HeadlessContentCacheInvalidator>();
        builder.AddNotificationHandler<ContentUnpublishedNotification, HeadlessContentCacheInvalidator>();
        builder.AddNotificationHandler<ContentDeletedNotification, HeadlessContentCacheInvalidator>();
        builder.AddNotificationHandler<ContentMovedNotification, HeadlessContentCacheInvalidator>();
        builder.AddNotificationHandler<ContentCacheRefresherNotification, HeadlessContentCacheInvalidator>();
    }
}
