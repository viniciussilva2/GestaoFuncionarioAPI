using GestaoFuncionario.Entities;

namespace GestaoFuncionario.Response;

public class LoginResponse
{
    public required string Mensagem { get; init; }
    public required string Token { get; init; }
    public DateTimeOffset ExpiraEm { get; init; }
    public required FuncionarioResponse Usuario { get; init; }

    public static LoginResponse Criar(string token, DateTimeOffset expiraEm, Funcionario funcionario) => new()
    {
        Mensagem = "Login realizado com sucesso.",
        Token = token,
        ExpiraEm = expiraEm,
        Usuario = new FuncionarioResponse
        {
            Mensagem = "Funcionário autenticado com sucesso.",
            IdFuncionario = funcionario.IdFuncionario,
            Nome = funcionario.Nome,
            Email = funcionario.Email,
            Telefone = funcionario.Telefone,
            Perfil = funcionario.Perfil,
            DataCadastro = funcionario.DataCadastro
        }
    };
}
