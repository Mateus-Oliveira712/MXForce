
namespace MXForce.MVC.Models;

public class CarrinhoItemViewModel
{
    public int ProdutoId { get; set; }

    public string Nome { get; set; } = "";

    public string ImagemUrl { get; set; } = "";

    public decimal PrecoUnitario { get; set; }

    public int Quantidade { get; set; }

    public decimal Subtotal =>
        PrecoUnitario * Quantidade;
}
