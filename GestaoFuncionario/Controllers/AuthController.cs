using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GestaoFuncionario.Entities;
using GestaoFuncionario.Repository;
using GestaoFuncionario.Request;
using GestaoFuncionario.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace GestaoFuncionario.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(
    IFuncionarioRepository repository,
    IPasswordHasher<Funcionario> passwordHasher,
    IConfiguration configuration) : ControllerBase
{
    [HttpPost("LoginFuncionario")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> LoginFuncionario([FromBody] LoginRequest request)
    {
        var funcionario = await repository.ObterPorEmailAsync(request.Email);
        if (funcionario is null || !funcionario.Ativo ||
            passwordHasher.VerifyHashedPassword(funcionario, funcionario.SenhaHash, request.Senha) == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
        }

        var minutos = configuration.GetValue("Jwt:ExpirationMinutes", 60);
        if (minutos is < 1 or > 1440)
        {
            throw new InvalidOperationException("Jwt:ExpirationMinutes deve estar entre 1 e 1440.");
        }

        var expiracao = DateTimeOffset.UtcNow.AddMinutes(minutos);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, funcionario.IdFuncionario.ToString()),
            new Claim(ClaimTypes.Name, funcionario.Nome),
            new Claim(ClaimTypes.Email, funcionario.Email),
            new Claim(ClaimTypes.Role, funcionario.Perfil)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"] ?? "GestaoFuncionario",
            audience: configuration["Jwt:Audience"] ?? "GestaoFuncionario",
            claims: claims,
            expires: expiracao.UtcDateTime,
            signingCredentials: credentials);

        return Ok(LoginResponse.Criar(new JwtSecurityTokenHandler().WriteToken(token), expiracao, funcionario));
    }

    [HttpPost("CadastrarFuncionario")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<FuncionarioResponse>> CadastrarFuncionario([FromBody] FuncionarioRequest request)
    {
        var funcionario = new Funcionario
        {
            Nome = request.Nome.Trim(),
            Email = request.Email.Trim(),
            SenhaHash = string.Empty,
            Telefone = string.IsNullOrWhiteSpace(request.Telefone) ? null : request.Telefone.Trim(),
            Perfil = request.Perfil,
            Ativo = true
        };
        funcionario.SenhaHash = passwordHasher.HashPassword(funcionario, request.Senha);

        try
        {
            funcionario.IdFuncionario = await repository.CriarAsync(funcionario);
        }
        catch (EmailJaCadastradoException exception)
        {
            return Conflict(new { mensagem = exception.Message });
        }

        var response = new FuncionarioResponse
        {
            Mensagem = "Funcionário cadastrado com sucesso.",
            IdFuncionario = funcionario.IdFuncionario,
            Nome = funcionario.Nome,
            Email = funcionario.Email,
            Telefone = funcionario.Telefone,
            Perfil = funcionario.Perfil,
            DataCadastro = funcionario.DataCadastro
        };
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPut("AlterarSenha")]
    [Authorize]
    public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaRequest request)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var id))
        {
            return Unauthorized(new { mensagem = "Token inválido ou usuário não identificado." });
        }

        var funcionario = await repository.ObterPorIdAsync(id);
        if (funcionario is null || !funcionario.Ativo)
        {
            return Unauthorized(new { mensagem = "Funcionário não encontrado ou inativo." });
        }

        if (passwordHasher.VerifyHashedPassword(funcionario, funcionario.SenhaHash, request.SenhaAtual) == PasswordVerificationResult.Failed)
        {
            return BadRequest(new { mensagem = "A senha atual está incorreta." });
        }

        funcionario.SenhaHash = passwordHasher.HashPassword(funcionario, request.NovaSenha);
        if (!await repository.AtualizarSenhaAsync(id, funcionario.SenhaHash))
        {
            return Unauthorized(new { mensagem = "Não foi possível validar o funcionário para alterar a senha." });
        }

        return Ok(new { mensagem = "Senha alterada com sucesso." });
    }
}
