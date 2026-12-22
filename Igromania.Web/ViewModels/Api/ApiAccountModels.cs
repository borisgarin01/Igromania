using System;
using System.ComponentModel.DataAnnotations;

namespace Igromania.Web.ViewModels.Api;

public sealed class ApiRegisterRequest
{
    [Required(ErrorMessage = "Укажите имя.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Укажите email.")]
    [EmailAddress(ErrorMessage = "Введите корректный email.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Введите пароль.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль должен быть не короче 8 символов.")]
    public string Password { get; set; }
}

public sealed class ApiLoginRequest
{
    [Required(ErrorMessage = "Укажите email или логин.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Введите пароль.")]
    public string Password { get; set; }

    public bool RememberMe { get; set; }
}

public sealed class MemberApiDto
{
    public string Id { get; set; }
    public Guid Key { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
    public string MemberTypeAlias { get; set; }
    public bool IsAdmin { get; set; }
}
