namespace GestaoFuncionario.Entities;

public class Funcionario
{
    public int IdFuncionario { get; set; }
    public required string Nome { get; set; }
    public required string SenhaHash { get; set; }
    public required string Email { get; set; }
    public string? Telefone { get; set; }
    public required string Perfil { get; set; }
    public bool Ativo { get; set; }
    public DateTimeOffset DataCadastro { get; set; }
}
