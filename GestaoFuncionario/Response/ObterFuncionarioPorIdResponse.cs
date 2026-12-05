namespace GestaoFuncionario.Response;

public class ObterFuncionarioPorIdResponse
{
    public required string Mensagem { get; init; }
    public FuncionarioConsultaResponse? Funcionario { get; init; }
}
