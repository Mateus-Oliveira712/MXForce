
using System.ComponentModel.DataAnnotations;

namespace MXForce.API.DTOs;

public class CadastroDto
{
    [Required]
    public string NomeCompleto { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Cpf { get; set; } = "";

    [Required, MinLength(6)]
    public string Senha { get; set; } = "";
}
