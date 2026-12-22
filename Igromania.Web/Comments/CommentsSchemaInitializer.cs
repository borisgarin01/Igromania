using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Infrastructure.Persistence;

namespace Igromania.Web.Comments;

public sealed class CommentsSchemaComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, CommentsSchemaInitializer>();
    }
}

public sealed class CommentsSchemaInitializer : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<CommentsSchemaInitializer> _logger;

    public CommentsSchemaInitializer(IServiceScopeFactory scopeFactory, ILogger<CommentsSchemaInitializer> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            using IServiceScope scope = _scopeFactory.CreateScope();
            var databaseFactory = scope.ServiceProvider.GetRequiredService<IUmbracoDatabaseFactory>();
            using IUmbracoDatabase database = databaseFactory.CreateDatabase();
            database.Execute(
                """
                IF OBJECT_ID(N'[dbo].[UserComments]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[UserComments](
                        [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [ContentId] int NOT NULL,
                        [MemberId] nvarchar(64) NOT NULL,
                        [MemberName] nvarchar(256) NULL,
                        [MemberEmail] nvarchar(256) NULL,
                        [Body] nvarchar(max) NOT NULL,
                        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_UserComments_CreatedAt] DEFAULT (SYSUTCDATETIME())
                    );
                    CREATE INDEX [IX_UserComments_ContentId] ON [dbo].[UserComments]([ContentId]);
                END
                """);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not initialize the UserComments table.");
        }

        return Task.CompletedTask;
    }
}
