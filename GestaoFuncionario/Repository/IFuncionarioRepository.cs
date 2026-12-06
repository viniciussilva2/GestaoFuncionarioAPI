using GestaoFuncionario.Entities;

namespace GestaoFuncionario.Repository;

public interface IFuncionarioRepository
{
    Task<Funcionario?> ObterPorEmailAsync(string email);
    Task<Funcionario?> ObterPorIdAsync(int id);
    Task<IReadOnlyList<Funcionario>> ObterTodosAsync();
    Task<int> CriarAsync(Funcionario funcionario);
    Task<bool> AtualizarAsync(Funcionario funcionario);
    Task<bool> RemoverAsync(int id);
    Task<int> RemoverTodosAsync();
    Task<bool> AtualizarSenhaAsync(int id, string senhaHash);
}
