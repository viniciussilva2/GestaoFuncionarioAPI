using System.ComponentModel.DataAnnotations;

namespace GestaoFuncionario.Request;

public class AlterarSenhaRequest
{
    [Required]
    public string SenhaAtual { get; set; } = string.Empty;

    [Required, MinLength(12)]
    public string NovaSenha { get; set; } = string.Empty;
}
