
using System.ComponentModel.DataAnnotations;

namespace MXForce.API.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome completo é obrigatório.")]
    [StringLength(150, MinimumLength = 3,
        ErrorMessage = "O nome deve ter entre 3 e 150 caracteres.")]
    public string NomeCompleto { get; set; } = "";

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [RegularExpression(@"^\d{11}$",
        ErrorMessage = "O CPF deve conter exatamente 11 números.")]
    public string Cpf { get; set; } = "";

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string SenhaHash { get; set; } = "";

    public bool EhAdministrador { get; set; } = false;
}
