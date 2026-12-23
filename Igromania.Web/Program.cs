using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Igromania.Web.ViewModels.Home;
using Igromania.Web.ViewModels.Review;
using Igromania.Web.ViewModels.News;
using Igromania.Web.ViewModels.Article;
using Igromania.Web.Games;
using Igromania.Web.Headless;
using Igromania.Web.Info;
using Igromania.Web.Live;
using Igromania.Web.News;
using Igromania.Web.Reviews;
using Igromania.Web.ViewModels.Live;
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
        builder.Services.AddScoped<ReviewViewModelFactory>();
        builder.Services.AddScoped<NewsViewModelFactory>();
        builder.Services.AddScoped<ArticleViewModelFactory>();
        builder.Services.AddScoped<IReviewContentService, ReviewContentService>();
        builder.Services.AddScoped<INewsContentService, NewsContentService>();
        builder.Services.AddSingleton<GameCatalog>();
        builder.Services.AddSingleton<InfoPageCatalog>();
        builder.Services.AddMemoryCache();
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("PublicHeadlessApi", policy =>
                policy
                    .AllowAnyOrigin()
                    .AllowAnyHeader()
                    .WithMethods("GET", "OPTIONS")
                    .WithExposedHeaders("X-Total-Count"));
        });
        builder.Services.AddSingleton<LiveContentClient>();
        builder.Services.AddScoped<LiveMaterialViewModelFactory>();
        builder.Services.AddScoped<HeadlessContentService>();
        builder.Services.AddScoped<ICommentService, CommentService>();
        builder.Services.AddScoped<IMemberRoleService, MemberRoleService>();

        WebApplication app = builder.Build();

        await app.BootUmbracoAsync();

        // The public read API may be consumed from browser applications on other origins.
        // Applying the policy through UseWhen avoids opening CORS for admin/account endpoints.
        app.UseWhen(
            context => context.Request.Path.StartsWithSegments("/api/headless/v1"),
            branch => branch.UseCors("PublicHeadlessApi"));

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
