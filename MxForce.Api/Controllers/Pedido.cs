namespace MXForce.API.Models;

public class Pedido
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public DateTime DataPedido { get; set; }
        = DateTime.UtcNow;

    public decimal ValorTotal { get; set; }
    public string FormaPagamento { get; set; } = "";
    public string Status { get; set; } = "Pendente";

    public List<ItemPedido> Itens { get; set; } = new();
}