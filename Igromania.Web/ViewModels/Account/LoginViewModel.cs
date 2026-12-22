using System.ComponentModel.DataAnnotations;

namespace Igromania.Web.ViewModels.Account;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Укажите email или логин.")]
    [Display(Name = "Email или логин")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Введите пароль.")]
    [System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; }

    [Display(Name = "Запомнить меня")]
    public bool RememberMe { get; set; }

    public string ReturnUrl { get; set; }
}
