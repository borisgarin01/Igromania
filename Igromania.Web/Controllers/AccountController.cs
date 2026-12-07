using System.Threading.Tasks;
using Igromania.Web.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Web.Common.Security;

namespace Igromania.Web.Controllers;

/// <summary>
/// Front-end account pages: /account/login, /account/register, /account/logout.
/// These are plain MVC actions, so they work without any content nodes in Umbraco.
/// </summary>
[Route("account")]
public sealed class AccountController : Controller
{
    // Alias of the member type created in Settings -> Member Types (the default one is "Member").
    private const string MemberTypeAlias = "Member";

    private readonly IMemberManager _memberManager;
    private readonly IMemberSignInManager _memberSignInManager;
    private readonly IMemberService _memberService;

    public AccountController(
        IMemberManager memberManager,
        IMemberSignInManager memberSignInManager,
        IMemberService memberService)
    {
        _memberManager = memberManager;
        _memberSignInManager = memberSignInManager;
        _memberService = memberService;
    }

    [HttpGet("login")]
    public IActionResult Login(string returnUrl)
        => View(new LoginModel { ReturnUrl = returnUrl });

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (ModelState.IsValid is false)
        {
            return View(model);
        }

        // Members are looked up by email, but the sign-in manager expects the username
        // (which is not necessarily the email when the member was created in the back office).
        MemberIdentityUser member = await _memberManager.FindByEmailAsync(model.Email);
        if (member is null)
        {
            ModelState.AddModelError(string.Empty, "Неверный email или пароль.");
            return View(model);
        }

        Microsoft.AspNetCore.Identity.SignInResult result = await _memberSignInManager.PasswordSignInAsync(
            member.UserName,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return RedirectToLocal(model.ReturnUrl);
        }

        ModelState.AddModelError(
            string.Empty,
            result.IsLockedOut
                ? "Аккаунт временно заблокирован, попробуйте позже."
                : "Неверный email или пароль.");

        return View(model);
    }

    [HttpGet("register")]
    public IActionResult Register() => View(new RegisterModel());

    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        if (ModelState.IsValid is false)
        {
            return View(model);
        }

        if (await _memberManager.FindByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "Этот email уже зарегистрирован.");
            return View(model);
        }

        // Username and email are the same: members log in with their email address.
        MemberIdentityUser identityUser = MemberIdentityUser.CreateNew(
            model.Email,
            model.Email,
            MemberTypeAlias,
            isApproved: true,
            model.Name);

        IdentityResult result = await _memberManager.CreateAsync(identityUser, model.Password);

        if (result.Succeeded is false)
        {
            foreach (IdentityError error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // The identity user is persisted, the IMember row is what the back office shows.
        IMember member = _memberService.GetById(identityUser.Key);
        if (member is not null)
        {
            // Custom member properties would be written here, e.g. member.Properties["firstName"]?.SetValue(model.Name);
            _memberService.Save(member);
        }

        await _memberSignInManager.SignInAsync(identityUser, isPersistent: false);
        return Redirect("/");
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _memberSignInManager.SignOutAsync();
        return Redirect("/");
    }

    private IActionResult RedirectToLocal(string returnUrl)
        => Redirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
}
