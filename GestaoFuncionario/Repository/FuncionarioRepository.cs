using GestaoFuncionario.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GestaoFuncionario.Repository;

public class FuncionarioRepository(IConfiguration configuration) : IFuncionarioRepository
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");

    public async Task<Funcionario?> ObterPorEmailAsync(string email)
    {
        const string sql = "SELECT IdFuncionario, Nome, SenhaHash, Email, Telefone, Perfil, Ativo, DataCadastro FROM dbo.Funcionario WHERE Email = @Email";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? LerFuncionario(reader) : null;
    }

    public async Task<Funcionario?> ObterPorIdAsync(int id)
    {
        const string sql = "SELECT IdFuncionario, Nome, SenhaHash, Email, Telefone, Perfil, Ativo, DataCadastro FROM dbo.Funcionario WHERE IdFuncionario = @IdFuncionario";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@IdFuncionario", SqlDbType.Int).Value = id;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? LerFuncionario(reader) : null;
    }

    public async Task<IReadOnlyList<Funcionario>> ObterTodosAsync()
    {
        const string sql = "SELECT IdFuncionario, Nome, SenhaHash, Email, Telefone, Perfil, Ativo, DataCadastro FROM dbo.Funcionario ORDER BY IdFuncionario";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        var funcionarios = new List<Funcionario>();
        while (await reader.ReadAsync())
        {
            funcionarios.Add(LerFuncionario(reader));
        }

        return funcionarios;
    }

    public async Task<int> CriarAsync(Funcionario funcionario)
    {
        const string sql = "INSERT INTO dbo.Funcionario (Nome, SenhaHash, Email, Telefone, Perfil) OUTPUT INSERTED.IdFuncionario, INSERTED.DataCadastro VALUES (@Nome, @SenhaHash, @Email, @Telefone, @Perfil)";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Nome", SqlDbType.NVarChar, 150).Value = funcionario.Nome;
        command.Parameters.Add("@SenhaHash", SqlDbType.NVarChar, 500).Value = funcionario.SenhaHash;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = funcionario.Email;
        command.Parameters.Add("@Telefone", SqlDbType.NVarChar, 30).Value = (object?)funcionario.Telefone ?? DBNull.Value;
        command.Parameters.Add("@Perfil", SqlDbType.VarChar, 20).Value = funcionario.Perfil;

        try
        {
            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                throw new InvalidOperationException("O banco não retornou o funcionário criado.");
            }

            funcionario.IdFuncionario = reader.GetInt32(0);
            funcionario.DataCadastro = reader.GetFieldValue<DateTimeOffset>(1);
            return funcionario.IdFuncionario;
        }
        catch (SqlException exception) when (exception.Number is 2601 or 2627)
        {
            throw new EmailJaCadastradoException("Já existe um funcionário cadastrado com este e-mail.", exception);
        }
    }

    public async Task<bool> AtualizarAsync(Funcionario funcionario)
    {
        const string sql = "UPDATE dbo.Funcionario SET Nome = @Nome, Email = @Email, Telefone = @Telefone, Perfil = @Perfil, DataAtualizacao = SYSDATETIMEOFFSET() WHERE IdFuncionario = @IdFuncionario AND Ativo = 1";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Nome", SqlDbType.NVarChar, 150).Value = funcionario.Nome;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = funcionario.Email;
        command.Parameters.Add("@Telefone", SqlDbType.NVarChar, 30).Value = (object?)funcionario.Telefone ?? DBNull.Value;
        command.Parameters.Add("@Perfil", SqlDbType.VarChar, 20).Value = funcionario.Perfil;
        command.Parameters.Add("@IdFuncionario", SqlDbType.Int).Value = funcionario.IdFuncionario;

        try
        {
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync() == 1;
        }
        catch (SqlException exception) when (exception.Number is 2601 or 2627)
        {
            throw new EmailJaCadastradoException("Já existe um funcionário cadastrado com este e-mail.", exception);
        }
    }

    public async Task<bool> RemoverAsync(int id)
    {
        const string sql = "DELETE FROM dbo.Funcionario WHERE IdFuncionario = @IdFuncionario";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@IdFuncionario", SqlDbType.Int).Value = id;
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() == 1;
    }

    public async Task<int> RemoverTodosAsync()
    {
        const string sql = "DELETE FROM dbo.Funcionario";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> AtualizarSenhaAsync(int id, string senhaHash)
    {
        const string sql = "UPDATE dbo.Funcionario SET SenhaHash = @SenhaHash, DataAtualizacao = SYSDATETIMEOFFSET() WHERE IdFuncionario = @IdFuncionario AND Ativo = 1";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@SenhaHash", SqlDbType.NVarChar, 500).Value = senhaHash;
        command.Parameters.Add("@IdFuncionario", SqlDbType.Int).Value = id;
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() == 1;
    }

    private static Funcionario LerFuncionario(SqlDataReader reader) => new()
    {
        IdFuncionario = reader.GetInt32(0),
        Nome = reader.GetString(1),
        SenhaHash = reader.GetString(2),
        Email = reader.GetString(3),
        Telefone = reader.IsDBNull(4) ? null : reader.GetString(4),
        Perfil = reader.GetString(5),
        Ativo = reader.GetBoolean(6),
        DataCadastro = reader.GetFieldValue<DateTimeOffset>(7)
    };
}
