
using Microsoft.AspNetCore.Mvc;
using MXForce.MVC.Models;
using System.Net.Http.Json;

namespace MXForce.MVC.Controllers;

public class ProdutosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ProdutosController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // =====================================
    // CARREGAR PRODUTOS DA API
    // =====================================
    private async Task<List<ProdutoViewModel>>
        CarregarProdutosAsync()
    {
        var client = _httpClientFactory
            .CreateClient("MXForceAPI");

        var produtos = await client
            .GetFromJsonAsync<List<ProdutoViewModel>>(
                "api/produtos");

        return produtos ?? new List<ProdutoViewModel>();
    }

    // =====================================
    // TODOS OS PRODUTOS
    // =====================================
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Todos os Produtos";
        ViewData["Titulo"] = "Todos os Produtos";

        var produtos = await CarregarProdutosAsync();

        return View("Lista", produtos);
    }

    // =====================================
    // EQUIPAMENTOS
    // =====================================
    [HttpGet]
    public async Task<IActionResult> Equipamentos()
    {
        ViewData["Title"] = "Equipamentos";
        ViewData["Titulo"] = "Equipamentos";

        var produtos = await CarregarProdutosAsync();

        var equipamentos = produtos
            .Where(p => string.Equals(
                p.Categoria,
                "Equipamentos",
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        return View("Lista", equipamentos);
    }

    // =====================================
    // PEÇAS
    // =====================================
    [HttpGet]
    public async Task<IActionResult> Pecas()
    {
        ViewData["Title"] = "Peças";
        ViewData["Titulo"] = "Peças";

        var produtos = await CarregarProdutosAsync();

        var pecas = produtos
            .Where(p =>
                string.Equals(
                    p.Categoria,
                    "Peças",
                    StringComparison.OrdinalIgnoreCase)
                ||
                string.Equals(
                    p.Categoria,
                    "Pecas",
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        return View("Lista", pecas);
    }

    // =====================================
    // PROMOÇÕES
    // =====================================
    [HttpGet]
    public async Task<IActionResult> Promocoes()
    {
        ViewData["Title"] = "Promoções";
        ViewData["Titulo"] = "Promoções";

        var produtos = await CarregarProdutosAsync();

        var promocoes = produtos
            .Where(p =>
                p.PrecoPromocional.HasValue &&
                p.PrecoPromocional.Value < p.Preco)
            .ToList();

        return View("Lista", promocoes);
    }

    // =====================================
    // PESQUISAR PRODUTOS
    // =====================================
    [HttpGet]
    public async Task<IActionResult> Buscar(string? termo)
    {
        ViewData["Title"] = "Resultado da Busca";
        ViewData["Titulo"] = "Resultado da Busca";
        ViewData["Termo"] = termo;

        var produtos = await CarregarProdutosAsync();

        if (!string.IsNullOrWhiteSpace(termo))
        {
            termo = termo.Trim();

            produtos = produtos
                .Where(p =>
                    p.Nome.Contains(
                        termo,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    p.Descricao.Contains(
                        termo,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return View("Lista", produtos);
    }
}
