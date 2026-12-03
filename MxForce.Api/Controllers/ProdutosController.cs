
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MXForce.API.Models;
using MXForce.API.Services;

namespace MXForce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService _service;

    public ProdutosController(ProdutoService service)
    {
        _service = service;
    }

    // =====================================
    // LISTAR TODOS OS PRODUTOS
    // =====================================
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var produtos = await _service.ListarAsync();

        return Ok(produtos);
    }

    // =====================================
    // BUSCAR PRODUTO POR ID
    // =====================================
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> Buscar(int id)
    {
        var produto = await _service.BuscarPorIdAsync(id);

        if (produto == null)
            return NotFound();

        return Ok(produto);
    }

    // =====================================
    // CADASTRAR PRODUTO - SOMENTE ADMIN
    // =====================================
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Cadastrar(
        Produto produto)
    {
        var produtoCadastrado =
            await _service.CadastrarAsync(produto);

        if (produtoCadastrado == null)
        {
            return BadRequest(
                "Dados do produto inválidos.");
        }

        return CreatedAtAction(
            nameof(Buscar),
            new { id = produtoCadastrado.Id },
            produtoCadastrado
        );
    }

    // =====================================
    // EDITAR PRODUTO - SOMENTE ADMIN
    // =====================================
    [Authorize(Roles = "Administrador")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(
        int id, Produto produto)
    {
        var produtoExistente =
            await _service.BuscarPorIdAsync(id);

        if (produtoExistente == null)
        {
            return NotFound(
                "Produto não encontrado.");
        }

        var produtoAtualizado =
            await _service.AtualizarAsync(id, produto);

        if (produtoAtualizado == null)
        {
            return BadRequest(
                "Dados do produto inválidos.");
        }

        return Ok(produtoAtualizado);
    }

    // =====================================
    // EXCLUIR PRODUTO - SOMENTE ADMIN
    // =====================================
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        if (id <= 0)
        {
            return BadRequest(
                "Código do produto inválido.");
        }

        var produto =
            await _service.BuscarPorIdAsync(id);

        if (produto == null)
        {
            return NotFound(
                "Produto não encontrado.");
        }

        if (await _service.PossuiPedidosAsync(id))
        {
            return Conflict(
                "Este produto não pode ser excluído, " +
                "pois está vinculado a pedidos.");
        }

        var excluido =
            await _service.ExcluirAsync(id);

        if (!excluido)
        {
            return Conflict(
                "Não foi possível excluir o produto. " +
                "Verifique se existem vínculos no banco de dados.");
        }

        return Ok(new
        {
            mensagem = "Produto excluído com sucesso!"
        });
    }
}
