using System.ComponentModel.DataAnnotations;

namespace MXForce.MVC.Models;

public class CadastroViewModel
{
    [Required(ErrorMessage = "Informe seu nome completo.")]
    public string NomeCompleto { get; set; } = "";

    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Informe seu CPF.")]
    public string Cpf { get; set; } = "";

    [Required(ErrorMessage = "Informe uma senha.")]
    [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = "";

    [Required(ErrorMessage = "Confirme sua senha.")]
    [Compare("Senha", ErrorMessage = "As senhas não coincidem.")]
    [DataType(DataType.Password)]
    public string ConfirmarSenha { get; set; } = "";
}
