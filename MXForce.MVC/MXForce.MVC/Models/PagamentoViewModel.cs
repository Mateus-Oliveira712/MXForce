using System.ComponentModel.DataAnnotations;

namespace MXForce.MVC.Models;

public class PagamentoViewModel
{
    [Required(ErrorMessage = "Escolha a forma de pagamento.")]
    public string FormaPagamento { get; set; } = "";

    public List<CarrinhoItemViewModel> Itens { get; set; }
        = new();

    public decimal Total =>
        Itens.Sum(x => x.Subtotal);
}
