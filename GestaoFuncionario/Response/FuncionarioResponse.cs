namespace GestaoFuncionario.Response;

public class FuncionarioResponse
{
    public required string Mensagem { get; init; }
    public int IdFuncionario { get; init; }
    public required string Nome { get; init; }
    public required string Email { get; init; }
    public string? Telefone { get; init; }
    public required string Perfil { get; init; }
    public DateTimeOffset DataCadastro { get; init; }
}
