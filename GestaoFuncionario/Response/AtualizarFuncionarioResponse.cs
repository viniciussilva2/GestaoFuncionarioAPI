namespace GestaoFuncionario.Response;

public class AtualizarFuncionarioResponse
{
    public bool Sucesso { get; init; }
    public required string Mensagem { get; init; }
    public FuncionarioConsultaResponse? Funcionario { get; init; }
}
