
using Microsoft.AspNetCore.Mvc;
using MXForce.API.DTOs;
using MXForce.API.Services;

namespace MXForce.API.Controllers;

[ApiController]
[Route("api/conta")]
public class ContaController : ControllerBase
{
    private readonly ContaService _service;
    private readonly TokenService _tokenService;

    public ContaController(
        ContaService service,
        TokenService tokenService)
    {
        _service = service;
        _tokenService = tokenService;
    }

    // =====================================
    // CADASTRO DE CLIENTES
    // =====================================
    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastro(
        CadastroDto dto)
    {
        var resultado = await _service.CadastrarAsync(dto);

        if (resultado.Erro != null)
        {
            if (resultado.Status == 409)
                return Conflict(resultado.Erro);

            return BadRequest(resultado.Erro);
        }

        var usuario = resultado.Usuario!;

        return Ok(new
        {
            usuario.Id,
            usuario.NomeCompleto,
            usuario.Email,
            Mensagem = "Cadastro realizado com sucesso!"
        });
    }

    // =====================================
    // LOGIN E GERAÇÃO DO TOKEN JWT
    // =====================================
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var usuario = await _service.LoginAsync(dto);

        if (usuario == null)
        {
            return Unauthorized(
                "E-mail ou senha inválidos.");
        }

        // GERAR TOKEN DE AUTENTICAÇÃO
        var token = _tokenService.GerarToken(usuario);

        return Ok(new
        {
            usuario.Id,
            usuario.NomeCompleto,
            usuario.Email,
            usuario.EhAdministrador,

            Token = token,

            Mensagem = "Login realizado com sucesso!"
        });
    }
}
