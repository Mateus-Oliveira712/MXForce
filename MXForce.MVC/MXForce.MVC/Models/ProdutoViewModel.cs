
namespace MXForce.MVC.Models;

public class ProdutoViewModel
{
    public int Id { get; set; }

    public string Nome { get; set; } = "";

    public string Descricao { get; set; } = "";

    public decimal Preco { get; set; }

    public decimal? PrecoPromocional { get; set; }

    public string Categoria { get; set; } = "";

    public string ImagemUrl { get; set; } = "";

    public int Estoque { get; set; }

    public decimal PrecoFinal =>
        PrecoPromocional ?? Preco;
}
