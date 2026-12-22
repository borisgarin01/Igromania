using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Web.Common.Security;

namespace Igromania.Web.Controllers;

[Route("account")]
public class AccountController : Controller
{
    private readonly IMemberManager _memberManager;
    private readonly IMemberSignInManager _memberSignInManager;

    public AccountController(IMemberManager memberManager, IMemberSignInManager memberSignInManager)
    {
        _memberManager = memberManager;
        _memberSignInManager = memberSignInManager;
    }

    [HttpGet("login")]
    public IActionResult Login(string returnUrl = "/")
    {
        if (_memberManager.IsLoggedIn())
        {
            return Redirect("/");
        }

        return View(new LoginViewModel
        {
            ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : "/"
        });
    }

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (ModelState.IsValid is false)
        {
            return View(model);
        }

        Microsoft.AspNetCore.Identity.SignInResult result = await _memberSignInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            string returnUrl = Url.IsLocalUrl(model.ReturnUrl) ? model.ReturnUrl : "/";
            return Redirect(returnUrl);
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Учётная запись временно заблокирована. Попробуйте позже.");
        }
        else if (result.IsNotAllowed)
        {
            ModelState.AddModelError(string.Empty, "Вход запрещён: участник не активирован или email не подтверждён.");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Неверный email/логин или пароль.");
        }

        return View(model);
    }

    [HttpGet("register")]
    public IActionResult Register()
    {
        if (_memberManager.IsLoggedIn())
        {
            return Redirect("/");
        }

        return View(new RegisterViewModel());
    }

    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid is false)
        {
            return View(model);
        }

        if (await _memberManager.FindByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "Участник с таким email уже зарегистрирован.");
            return View(model);
        }

        MemberIdentityUser identityUser = MemberIdentityUser.CreateNew(
            model.Email,
            model.Email,
            Constants.Conventions.MemberTypes.DefaultAlias,
            isApproved: true,
            name: model.Name);
        identityUser.EmailConfirmed = true;

        IdentityResult result = await _memberManager.CreateAsync(identityUser, model.Password);
        if (result.Succeeded is false)
        {
            foreach (IdentityError error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        Microsoft.AspNetCore.Identity.SignInResult signInResult = await _memberSignInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            isPersistent: false,
            lockoutOnFailure: false);

        if (signInResult.Succeeded)
        {
            return Redirect("/");
        }

        return RedirectToAction(nameof(Login));
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _memberSignInManager.SignOutAsync();
        return Redirect("/");
    }

    [HttpPost("vk")]
    [ValidateAntiForgeryToken]
    public IActionResult VkLogin(string returnUrl = "/")
    {
        return StartVkLogin(returnUrl);
    }

    [HttpGet("vk")]
    public IActionResult VkLoginGet(string returnUrl = "/")
    {
        return StartVkLogin(returnUrl);
    }

    [HttpGet("vk-callback")]
    public async Task<IActionResult> VkCallback(string returnUrl = "/")
    {
        string localReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
        ExternalLoginInfo loginInfo = await _memberSignInManager.GetExternalLoginInfoAsync();
        if (loginInfo is null)
        {
            TempData["AuthError"] = "Не удалось получить данные от VK ID.";
            return RedirectToAction(nameof(Login), new { returnUrl = localReturnUrl });
        }

        Microsoft.AspNetCore.Identity.SignInResult result = await _memberSignInManager.ExternalLoginSignInAsync(
            loginInfo,
            isPersistent: false,
            bypassTwoFactor: true);

        if (result.Succeeded)
        {
            await _memberSignInManager.UpdateExternalAuthenticationTokensAsync(loginInfo);
            return Redirect(localReturnUrl);
        }

        TempData["AuthError"] = GetExternalLoginError(result);
        return RedirectToAction(nameof(Login), new { returnUrl = localReturnUrl });
    }

    private IActionResult StartVkLogin(string returnUrl)
    {
        string localReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
        string redirectUri = Url.Action(
            nameof(VkCallback),
            "Account",
            new { returnUrl = localReturnUrl },
            Request.Scheme);
        AuthenticationProperties properties =
            _memberSignInManager.ConfigureExternalAuthenticationProperties(
                VkAuthenticationComposer.MemberScheme,
                redirectUri);

        return Challenge(properties, VkAuthenticationComposer.MemberScheme);
    }

    private static string GetExternalLoginError(Microsoft.AspNetCore.Identity.SignInResult result)
    {
        if (result == MemberSignInManager.AutoLinkSignInResult.FailedNoEmail)
        {
            return "VK не передал email. Разрешите доступ к email в настройках VK ID или зарегистрируйтесь по email.";
        }

        if (result == MemberSignInManager.AutoLinkSignInResult.FailedNoName)
        {
            return "VK не передал имя пользователя.";
        }

        if (result is MemberSignInManager.AutoLinkSignInResult autoLinkResult && autoLinkResult.Errors.Count > 0)
        {
            return string.Join(" ", autoLinkResult.Errors);
        }

        if (result == MemberSignInManager.ExternalLoginSignInResult.NotAllowed)
        {
            return "Вход через VK ID запрещён.";
        }

        if (result.IsLockedOut)
        {
            return "Учётная запись временно заблокирована.";
        }

        if (result.IsNotAllowed)
        {
            return "Вход запрещён: участник не активирован или данные не подтверждены.";
        }

        return "Не удалось войти через VK ID.";
    }
}
