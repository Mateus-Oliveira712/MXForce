
using Microsoft.AspNetCore.Mvc;
using MXForce.API.DTOs;
using MXForce.API.Services;

namespace MXForce.API.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _service;

    public PedidosController(PedidoService service)
    {
        _service = service;
    }

    // CRIAR PEDIDO
    [HttpPost]
    public async Task<IActionResult> Criar(
        CriarPedidoDto dto)
    {
        var resultado = await _service.CriarAsync(dto);

        if (resultado.Erro != null)
        {
            return BadRequest(resultado.Erro);
        }

        var pedido = resultado.Pedido!;

        return Ok(new
        {
            pedido.Id,
            pedido.ValorTotal,
            pedido.FormaPagamento,
            pedido.Status,
            Mensagem = "Pedido realizado com sucesso!"
        });
    }

    // BUSCAR PEDIDO POR ID
    [HttpGet("{id}")]
    public async Task<IActionResult> Buscar(int id)
    {
        var pedido = await _service.BuscarPorIdAsync(id);

        if (pedido == null)
            return NotFound();

        return Ok(new
        {
            pedido.Id,
            pedido.UsuarioId,
            pedido.DataPedido,
            pedido.ValorTotal,
            pedido.FormaPagamento,
            pedido.Status,

            Itens = pedido.Itens.Select(i => new
            {
                i.ProdutoId,
                Produto = i.Produto.Nome,
                i.Quantidade,
                i.PrecoUnitario
            })
        });
    }
}
