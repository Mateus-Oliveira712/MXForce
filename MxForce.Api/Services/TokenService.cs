
using Microsoft.IdentityModel.Tokens;
using MXForce.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MXForce.API.Services;

public class TokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // =====================================
    // GERAR TOKEN JWT
    // =====================================
    public string GerarToken(Usuario usuario)
    {
        var chave = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "A chave JWT não foi configurada.");

        var emissor = _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "O emissor JWT não foi configurado.");

        var audiencia = _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "A audiência JWT não foi configurada.");

        // Informações do usuário dentro do token
        var claims = new List<Claim>
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                usuario.Id.ToString()),

            new Claim(
                JwtRegisteredClaimNames.Email,
                usuario.Email),

            new Claim(
                ClaimTypes.Name,
                usuario.NomeCompleto),

            new Claim(
                ClaimTypes.Role,
                usuario.EhAdministrador
                    ? "Administrador"
                    : "Cliente")
        };

        // Assinatura criptográfica
        var chaveSegura = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(chave));

        var credenciais = new SigningCredentials(
            chaveSegura,
            SecurityAlgorithms.HmacSha256);

        // Token válido por 2 horas
        var token = new JwtSecurityToken(
            issuer: emissor,
            audience: audiencia,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credenciais);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}
