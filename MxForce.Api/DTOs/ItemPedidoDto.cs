
using System.ComponentModel.DataAnnotations;

namespace MXForce.API.DTOs;

public class ItemPedidoDto
{
    [Range(1, int.MaxValue)]
    public int ProdutoId { get; set; }

    [Range(1, 100)]
    public int Quantidade { get; set; }
}
