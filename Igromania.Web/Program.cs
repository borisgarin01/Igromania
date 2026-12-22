using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Igromania.Web.ViewModels.Home;
using Igromania.Web.Comments;
using Igromania.Web.Cms;
using Umbraco.Cms.Core.DependencyInjection;

namespace Igromania.Web;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.CreateUmbracoBuilder()
            .AddBackOffice()
            .AddWebsite()
            .AddDeliveryApi()
            .AddComposers()
            .Build();

        builder.Services.AddScoped<HomeViewModelFactory>();
        builder.Services.AddScoped<ICommentService, CommentService>();
        builder.Services.AddScoped<IMemberRoleService, MemberRoleService>();

        WebApplication app = builder.Build();

        await app.BootUmbracoAsync();

        app.UseUmbraco()
            .WithMiddleware(u =>
            {
                u.UseBackOffice();
                u.UseWebsite();
            })
            .WithEndpoints(u =>
            {
                u.UseBackOfficeEndpoints();
                u.UseWebsiteEndpoints();
            });

        // Attribute-routed controllers, e.g. /account/login and /account/register.
        app.MapControllers();

        await app.RunAsync();
    }
}
