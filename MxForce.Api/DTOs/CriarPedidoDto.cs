
using System.ComponentModel.DataAnnotations;

namespace MXForce.API.DTOs;

public class CriarPedidoDto
{
    [Range(1, int.MaxValue)]
    public int UsuarioId { get; set; }

    [Required]
    public string FormaPagamento { get; set; } = "";

    [Required, MinLength(1)]
    public List<ItemPedidoDto> Itens { get; set; } = new();
}
