using System.Security.Claims;
using System.Threading.Tasks;
using AspNet.Security.OAuth.VkId;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Web.Common.Security;
using Umbraco.Extensions;

namespace Igromania.Web.Cms;

public sealed class VkAuthenticationComposer : IComposer
{
    public const string SchemeName = "VkId";
    public const string MemberScheme = Constants.Security.MemberExternalAuthenticationTypePrefix + SchemeName;

    public void Compose(IUmbracoBuilder builder)
    {
        string clientId = builder.Config["VkId:ClientId"];
        string clientSecret = builder.Config["VkId:ClientSecret"];
        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
        {
            return;
        }

        string authUri = builder.Config["VkId:AuthUri"];
        string tokenUri = builder.Config["VkId:TokenUri"];
        string callbackPath = builder.Config["VkId:CallbackPath"];
        if (string.IsNullOrWhiteSpace(callbackPath))
        {
            callbackPath = "/signin-vkid";
        }

        string memberScheme = Constants.Security.MemberExternalAuthenticationTypePrefix + SchemeName;
        builder.AddMemberExternalLogins(logins =>
        {
            logins.AddMemberLogin(
                memberAuthenticationBuilder =>
                {
                    memberAuthenticationBuilder.AddVkId(
                        memberScheme,
                        options =>
                        {
                            options.ClientId = clientId;
                            options.ClientSecret = clientSecret;
                            if (string.IsNullOrWhiteSpace(authUri) is false)
                            {
                                options.AuthorizationEndpoint = authUri;
                            }

                            if (string.IsNullOrWhiteSpace(tokenUri) is false)
                            {
                                options.TokenEndpoint = tokenUri;
                            }

                            options.CallbackPath = callbackPath;
                            options.SaveTokens = true;
                            options.Scope.Add("email");
                            // VK ID returns names in separate claims; ClaimTypes.Name is needed
                            // by Umbraco's member auto-linking to create a display name.
                            options.ClaimActions.MapJsonKey(ClaimTypes.Name, "first_name");
                            options.ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
                            options.Events.OnRemoteFailure = context =>
                            {
                                context.Response.Redirect("/account/login?error=vk");
                                context.HandleResponse();
                                return Task.CompletedTask;
                            };
                        });
                },
                providerOptions =>
                {
                    providerOptions.AutoLinkOptions = new MemberExternalSignInAutoLinkOptions(
                        autoLinkExternalAccount: true,
                        defaultIsApproved: true,
                        defaultMemberTypeAlias: Constants.Conventions.MemberTypes.DefaultAlias)
                    {
                        OnAutoLinking = SyncVkProfile,
                        OnExternalLogin = (member, loginInfo) =>
                        {
                            SyncVkProfile(member, loginInfo);
                            return true;
                        }
                    };
                });
        });
    }

    private static void SyncVkProfile(MemberIdentityUser member, ExternalLoginInfo loginInfo)
    {
        string givenName = loginInfo.Principal?.FindFirstValue(ClaimTypes.GivenName);
        string surname = loginInfo.Principal?.FindFirstValue(ClaimTypes.Surname);
        string fullName = $"{givenName} {surname}".Trim();
        if (string.IsNullOrWhiteSpace(fullName) is false)
        {
            member.Name = fullName;
        }

        member.EmailConfirmed = true;
    }
}
