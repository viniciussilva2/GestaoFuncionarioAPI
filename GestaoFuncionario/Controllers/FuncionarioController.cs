using GestaoFuncionario.Repository;
using GestaoFuncionario.Request;
using GestaoFuncionario.Response;
using GestaoFuncionario.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoFuncionario.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Administrador,Comum")]
public class FuncionarioController(FuncionarioService funcionarioService) : ControllerBase
{
    [HttpGet("ObterFuncionarios")]
    public async Task<ActionResult<ObterFuncionariosResponse>> ObterFuncionarios()
    {
        var resultado = await funcionarioService.ObterFuncionariosAsync();

        if (resultado == null || resultado.Funcionarios.Count == 0)
        {
            return NotFound(new { mensagem = "Nenhum funcionário encontrado." });
        }

        return Ok(resultado);
    }

    [HttpGet("ObterFuncionarioPorId/{id:int}")]
    public async Task<ActionResult<ObterFuncionarioPorIdResponse>> ObterFuncionarioPorId(int id)
    {

        if (id == 0)
        {
            return BadRequest(new { mensagem = "O ID do funcionário deve ser maior que zero." });
        }

        var resultado = await funcionarioService.ObterFuncionarioPorIdAsync(id);
        return resultado.Funcionario is null ? NotFound(resultado) : Ok(resultado);
    }

    [HttpPut("AtualizarFuncionario/{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<AtualizarFuncionarioResponse>> AtualizarFuncionario(int id, [FromBody] FuncionarioAtualizacaoRequest request)
    {
        if (id == 0)
        {
            return BadRequest(new { mensagem = "O ID do funcionário deve ser maior que zero." });
        }

        try
        {
            var resultado = await funcionarioService.AtualizarFuncionarioAsync(id, request);
            return resultado.Funcionario is null ? NotFound(resultado) : Ok(resultado);
        }
        catch (EmailJaCadastradoException exception)
        {
            return Conflict(new { mensagem = exception.Message });
        }
    }

    [HttpDelete("RemoverFuncionario/{id:int:min(1)}")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<RemoverFuncionarioResponse>> RemoverFuncionario(int id)
    {
        var resultado = await funcionarioService.RemoverFuncionarioAsync(id);
        return resultado.Sucesso ? Ok(resultado) : NotFound(resultado);
    }

    [HttpDelete("RemoverTodosFuncionarios")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<RemoverTodosFuncionariosResponse>> RemoverTodosFuncionarios()
    {
        var resultado = await funcionarioService.RemoverTodosFuncionariosAsync();
        return Ok(resultado);
    }
}
