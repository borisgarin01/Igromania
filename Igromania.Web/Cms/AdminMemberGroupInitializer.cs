using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Services;

namespace Igromania.Web.Cms;

public sealed class AdminMemberGroupComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, AdminMemberGroupInitializer>();
    }
}

public sealed class AdminMemberGroupInitializer : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AdminMemberGroupInitializer> _logger;

    public AdminMemberGroupInitializer(IServiceScopeFactory scopeFactory, ILogger<AdminMemberGroupInitializer> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            using IServiceScope scope = _scopeFactory.CreateScope();
            IMemberGroupService memberGroupService = scope.ServiceProvider.GetRequiredService<IMemberGroupService>();

            foreach (string groupName in new[] { MemberRoles.Admin, MemberRoles.Editor })
            {
                if (await memberGroupService.GetByNameAsync(groupName) is not null)
                {
                    continue;
                }

                var result = await memberGroupService.CreateAsync(new MemberGroup { Name = groupName });
                if (result.Success is false)
                {
                    _logger.LogError("Could not create the member group '{Group}': {Status}", groupName, result.Result);
                }
            }
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not ensure the admin member group.");
        }
    }
}
