using System.Threading.Tasks;
using Igromania.Web.ViewModels.Api;
using Igromania.Web.Cms;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Web.Common.Security;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/account")]
public sealed class AccountApiController : ControllerBase
{
    private readonly IMemberManager _memberManager;
    private readonly IMemberSignInManager _memberSignInManager;
    private readonly IMemberRoleService _memberRoleService;

    public AccountApiController(
        IMemberManager memberManager,
        IMemberSignInManager memberSignInManager,
        IMemberRoleService memberRoleService)
    {
        _memberManager = memberManager;
        _memberSignInManager = memberSignInManager;
        _memberRoleService = memberRoleService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(ApiRegisterRequest request)
    {
        if (request is null)
        {
            return BadRequest();
        }

        if (await _memberManager.FindByEmailAsync(request.Email) is not null)
        {
            return Conflict(new { message = "Участник с таким email уже зарегистрирован." });
        }

        MemberIdentityUser identityUser = MemberIdentityUser.CreateNew(
            request.Email,
            request.Email,
            Constants.Conventions.MemberTypes.DefaultAlias,
            isApproved: true,
            name: request.Name);
        identityUser.EmailConfirmed = true;

        IdentityResult result = await _memberManager.CreateAsync(identityUser, request.Password);
        if (result.Succeeded is false)
        {
            foreach (IdentityError error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return ValidationProblem(ModelState);
        }

        Microsoft.AspNetCore.Identity.SignInResult signInResult = await _memberSignInManager.PasswordSignInAsync(
            request.Email,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: false);
        if (signInResult.Succeeded is false)
        {
            return StatusCode(500, new { message = "Участник создан, но автоматический вход не удался." });
        }

        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        if (member is null)
        {
            return StatusCode(500, new { message = "Не удалось получить созданного участника." });
        }

        return CreatedAtAction(nameof(Me), null, await ToDtoAsync(member));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(ApiLoginRequest request)
    {
        if (request is null)
        {
            return BadRequest();
        }

        Microsoft.AspNetCore.Identity.SignInResult result = await _memberSignInManager.PasswordSignInAsync(
            request.Email,
            request.Password,
            request.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded is false)
        {
            string message = result.IsLockedOut
                ? "Учётная запись временно заблокирована."
                : result.IsNotAllowed
                    ? "Вход запрещён: участник не активирован или email не подтверждён."
                    : "Неверный email/логин или пароль.";

            return Unauthorized(new { message });
        }

        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        if (member is null)
        {
            return StatusCode(500, new { message = "Не удалось получить данные участника." });
        }

        return Ok(await ToDtoAsync(member));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _memberSignInManager.SignOutAsync();
        return NoContent();
    }

    [HttpGet("me")]
    public async Task<ActionResult<MemberApiDto>> Me()
    {
        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        return member is null ? Unauthorized() : Ok(await ToDtoAsync(member));
    }

    private async Task<MemberApiDto> ToDtoAsync(MemberIdentityUser member) => new()
    {
        Id = member.Id,
        Key = member.Key,
        Name = member.Name,
        Email = member.Email,
        UserName = member.UserName,
        MemberTypeAlias = member.MemberTypeAlias,
        IsAdmin = await _memberRoleService.IsCurrentMemberAdminAsync()
    };
}
