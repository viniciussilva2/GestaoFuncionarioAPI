using System.ComponentModel.DataAnnotations;

namespace GestaoFuncionario.Request;

public class LoginRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Senha { get; set; } = string.Empty;
}
