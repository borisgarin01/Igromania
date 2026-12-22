using System.ComponentModel.DataAnnotations;

namespace Igromania.Web.ViewModels.Api;

public sealed class ApiCreateCommentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Некорректный идентификатор контента.")]
    public int ContentId { get; set; }

    [Required(ErrorMessage = "Комментарий не может быть пустым.")]
    [StringLength(2000, ErrorMessage = "Комментарий не может быть длиннее 2000 символов.")]
    public string Body { get; set; }
}

public sealed class ApiUpdateCommentRequest
{
    [Required(ErrorMessage = "Комментарий не может быть пустым.")]
    [StringLength(2000, ErrorMessage = "Комментарий не может быть длиннее 2000 символов.")]
    public string Body { get; set; }
}
