using System.ComponentModel.DataAnnotations;

namespace GestaoFuncionario.Request;

public class FuncionarioAtualizacaoRequest
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Telefone { get; set; }

    [Required, RegularExpression("^(Administrador|Comum)$")]
    public string Perfil { get; set; } = string.Empty;
}
