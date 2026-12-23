using Igromania.Web.Headless;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;

namespace Igromania.Web.Cms;

/// <summary>
/// Drops all per-alias headless content lists from the Umbraco runtime cache after content changes.
/// </summary>
public sealed class HeadlessContentCacheInvalidator :
    INotificationHandler<ContentPublishedNotification>,
    INotificationHandler<ContentUnpublishedNotification>,
    INotificationHandler<ContentDeletedNotification>,
    INotificationHandler<ContentMovedNotification>,
    INotificationHandler<ContentCacheRefresherNotification>
{
    private readonly AppCaches _appCaches;

    public HeadlessContentCacheInvalidator(AppCaches appCaches)
    {
        _appCaches = appCaches;
    }

    public void Handle(ContentPublishedNotification notification) => Invalidate();

    public void Handle(ContentUnpublishedNotification notification) => Invalidate();

    public void Handle(ContentDeletedNotification notification) => Invalidate();

    public void Handle(ContentMovedNotification notification) => Invalidate();

    public void Handle(ContentCacheRefresherNotification notification) => Invalidate();

    private void Invalidate() =>
        _appCaches.RuntimeCache.ClearByKey(HeadlessContentService.CacheKeyPrefix);
}
