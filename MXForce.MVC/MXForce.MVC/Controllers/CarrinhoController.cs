
using Microsoft.AspNetCore.Mvc;
using MXForce.MVC.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace MXForce.MVC.Controllers;

public class CarrinhoController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    private const string ChaveCarrinho = "MXForceCarrinho";

    public CarrinhoController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private List<CarrinhoItemViewModel> ObterCarrinho()
    {
        var json = HttpContext.Session
            .GetString(ChaveCarrinho);

        if (string.IsNullOrEmpty(json))
            return new List<CarrinhoItemViewModel>();

        return JsonSerializer.Deserialize<
            List<CarrinhoItemViewModel>>(json)
            ?? new List<CarrinhoItemViewModel>();
    }

    private void SalvarCarrinho(
        List<CarrinhoItemViewModel> carrinho)
    {
        var json = JsonSerializer.Serialize(carrinho);

        HttpContext.Session.SetString(
            ChaveCarrinho, json);
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(ObterCarrinho());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adicionar(int produtoId)
    {
        if (produtoId <= 0)
            return BadRequest();

        var client = _httpClientFactory
            .CreateClient("MXForceAPI");

        ProdutoViewModel? produto;

        try
        {
            var resposta = await client.GetAsync(
                $"api/produtos/{produtoId}");

            if (!resposta.IsSuccessStatusCode)
            {
                TempData["Erro"] = "Produto não encontrado.";
                return RedirectToAction("Index", "Home");
            }

            produto = await resposta.Content
                .ReadFromJsonAsync<ProdutoViewModel>();
        }
        catch (HttpRequestException)
        {
            TempData["Erro"] =
                "Não foi possível conectar à API.";

            return RedirectToAction("Index", "Home");
        }
        catch (JsonException)
        {
            TempData["Erro"] =
                "Erro ao ler os dados do produto.";

            return RedirectToAction("Index", "Home");
        }

        if (produto == null || produto.Estoque <= 0)
        {
            TempData["Erro"] = "Produto indisponível.";
            return RedirectToAction("Index", "Home");
        }

        var carrinho = ObterCarrinho();

        var item = carrinho.FirstOrDefault(
            x => x.ProdutoId == produtoId);

        if (item == null)
        {
            carrinho.Add(new CarrinhoItemViewModel
            {
                ProdutoId = produto.Id,
                Nome = produto.Nome,
                ImagemUrl = produto.ImagemUrl,
                PrecoUnitario = produto.PrecoFinal,
                Quantidade = 1
            });
        }
        else
        {
            if (item.Quantidade >= produto.Estoque)
            {
                TempData["Erro"] =
                    "Quantidade máxima em estoque atingida.";

                return RedirectToAction("Index");
            }

            item.Quantidade++;
            item.PrecoUnitario = produto.PrecoFinal;
        }

        SalvarCarrinho(carrinho);

        TempData["Sucesso"] =
            "Produto adicionado ao carrinho!";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remover(int produtoId)
    {
        var carrinho = ObterCarrinho();

        carrinho.RemoveAll(
            x => x.ProdutoId == produtoId);

        SalvarCarrinho(carrinho);

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Limpar()
    {
        HttpContext.Session.Remove(ChaveCarrinho);

        return RedirectToAction("Index");
    }
}
