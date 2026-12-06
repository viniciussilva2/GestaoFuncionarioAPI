namespace GestaoFuncionario.Response;

public class RemoverTodosFuncionariosResponse
{
    public bool Sucesso { get; init; }
    public int QuantidadeRemovida { get; init; }
    public required string Mensagem { get; init; }
}
