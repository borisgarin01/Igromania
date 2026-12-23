using System;
using System.ComponentModel.DataAnnotations;

namespace Igromania.Web.ViewModels.Api;

public sealed class ApiLoginRequest
{
    [Required(ErrorMessage = "Укажите email или логин.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Введите пароль.")]
    public string Password { get; set; }

    public bool RememberMe { get; set; }
}
