using GestaoFuncionario.Entities;
using GestaoFuncionario.Repository;
using GestaoFuncionario.Request;
using GestaoFuncionario.Response;

namespace GestaoFuncionario.Service;

public class FuncionarioService(IFuncionarioRepository repository)
{
    public async Task<ObterFuncionariosResponse> ObterFuncionariosAsync()
    {
        var funcionarios = await repository.ObterTodosAsync();
        return new ObterFuncionariosResponse
        {
            Mensagem = funcionarios.Count == 0 ? "Nenhum funcionário encontrado." : "Funcionários obtidos com sucesso.",
            Funcionarios = funcionarios.Select(CriarFuncionarioConsultaResponse).ToArray()
        };
    }

    public async Task<ObterFuncionarioPorIdResponse> ObterFuncionarioPorIdAsync(int id)
    {
        var funcionario = await repository.ObterPorIdAsync(id);
        return new ObterFuncionarioPorIdResponse
        {
            Mensagem = funcionario is null ? "Funcionário não encontrado." : "Funcionário obtido com sucesso.",
            Funcionario = funcionario is null ? null : CriarFuncionarioConsultaResponse(funcionario)
        };
    }

    public async Task<RemoverFuncionarioResponse> RemoverFuncionarioAsync(int id)
    {
        if (!await repository.RemoverAsync(id))
        {
            return new RemoverFuncionarioResponse
            {
                Sucesso = false,
                Mensagem = "Funcionário não encontrado."
            };
        }

        return new RemoverFuncionarioResponse
        {
            Sucesso = true,
            Mensagem = "Funcionário removido com sucesso."
        };
    }

    public async Task<RemoverTodosFuncionariosResponse> RemoverTodosFuncionariosAsync()
    {
        var quantidadeRemovida = await repository.RemoverTodosAsync();
        return new RemoverTodosFuncionariosResponse
        {
            Sucesso = true,
            QuantidadeRemovida = quantidadeRemovida,
            Mensagem = quantidadeRemovida == 0 ? "Nenhum funcionário encontrado para remover." : "Funcionários removidos com sucesso."
        };
    }

    public async Task<AtualizarFuncionarioResponse> AtualizarFuncionarioAsync(int id, FuncionarioAtualizacaoRequest request)
    {
        var funcionario = await repository.ObterPorIdAsync(id);
        if (funcionario is null || !funcionario.Ativo)
        {
            return new AtualizarFuncionarioResponse
            {
                Sucesso = false,
                Mensagem = "Funcionário não encontrado ou inativo."
            };
        }

        funcionario.Nome = request.Nome.Trim();
        funcionario.Email = request.Email.Trim();
        funcionario.Telefone = string.IsNullOrWhiteSpace(request.Telefone) ? null : request.Telefone.Trim();
        funcionario.Perfil = request.Perfil;

        if (!await repository.AtualizarAsync(funcionario))
        {
            return new AtualizarFuncionarioResponse
            {
                Sucesso = false,
                Mensagem = "Não foi possível atualizar o funcionário; ele pode estar inativo ou ter sido removido."
            };
        }

        return new AtualizarFuncionarioResponse
        {
            Sucesso = true,
            Mensagem = "Funcionário atualizado com sucesso.",
            Funcionario = CriarFuncionarioConsultaResponse(funcionario)
        };
    }

    private static FuncionarioConsultaResponse CriarFuncionarioConsultaResponse(Funcionario funcionario) => new()
    {
        IdFuncionario = funcionario.IdFuncionario,
        Nome = funcionario.Nome,
        Email = funcionario.Email,
        Telefone = funcionario.Telefone,
        Perfil = funcionario.Perfil,
        Ativo = funcionario.Ativo,
        DataCadastro = funcionario.DataCadastro
    };
}
