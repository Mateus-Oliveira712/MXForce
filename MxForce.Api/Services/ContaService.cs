
using Microsoft.AspNetCore.Identity;
using MXForce.API.DTOs;
using MXForce.API.Models;
using MXForce.API.Repositories;

namespace MXForce.API.Services;

public class ContaService
{
    private readonly ContaRepository _repository;
    private readonly PasswordHasher<Usuario> _hasher = new();

    public ContaService(ContaRepository repository)
    {
        _repository = repository;
    }

    public async Task<(Usuario? Usuario, string? Erro, int Status)>
        CadastrarAsync(CadastroDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NomeCompleto)
            || string.IsNullOrWhiteSpace(dto.Email)
            || string.IsNullOrWhiteSpace(dto.Cpf)
            || string.IsNullOrWhiteSpace(dto.Senha))
        {
            return (null, "Preencha todos os campos.", 400);
        }

        var email = dto.Email.Trim().ToLowerInvariant();

        var cpf = new string(
            dto.Cpf.Where(char.IsDigit).ToArray());

        if (cpf.Length != 11)
        {
            return (null, "CPF deve conter 11 dígitos.", 400);
        }

        var existe = await _repository
            .EmailOuCpfExisteAsync(email, cpf);

        if (existe)
        {
            return (null, "E-mail ou CPF já cadastrado.", 409);
        }

        var usuario = new Usuario
        {
            NomeCompleto = dto.NomeCompleto.Trim(),
            Email = email,
            Cpf = cpf,

            // Todo cadastro público é de cliente comum
            EhAdministrador = false
        };

        usuario.SenhaHash = _hasher.HashPassword(
            usuario, dto.Senha);

        var cadastrado = await _repository
            .CadastrarAsync(usuario);

        return (cadastrado, null, 200);
    }

    public async Task<Usuario?> LoginAsync(LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email)
            || string.IsNullOrWhiteSpace(dto.Senha))
        {
            return null;
        }

        var email = dto.Email.Trim().ToLowerInvariant();

        var usuario = await _repository
            .BuscarPorEmailAsync(email);

        if (usuario == null)
            return null;

        var resultado = _hasher.VerifyHashedPassword(
            usuario,
            usuario.SenhaHash,
            dto.Senha);

        if (resultado == PasswordVerificationResult.Failed)
            return null;

        return usuario;
    }
}
