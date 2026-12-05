namespace GestaoFuncionario.Response;

public class ObterFuncionariosResponse
{
    public required string Mensagem { get; init; }
    public required IReadOnlyList<FuncionarioConsultaResponse> Funcionarios { get; init; }
}

public class FuncionarioConsultaResponse
{
    public int IdFuncionario { get; init; }
    public required string Nome { get; init; }
    public required string Email { get; init; }
    public string? Telefone { get; init; }
    public required string Perfil { get; init; }
    public bool Ativo { get; init; }
    public DateTimeOffset DataCadastro { get; init; }
}
