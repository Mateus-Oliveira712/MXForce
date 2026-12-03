
using Microsoft.AspNetCore.Mvc;
using MXForce.MVC.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace MXForce.MVC.Controllers;

public class PagamentoController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PagamentoController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private List<CarrinhoItemViewModel> ObterCarrinho()
    {
        var json = HttpContext.Session
            .GetString("MXForceCarrinho");

        if (string.IsNullOrEmpty(json))
            return new();

        return JsonSerializer.Deserialize<
            List<CarrinhoItemViewModel>>(json) ?? new();
    }

    [HttpGet]
    public IActionResult Index()
    {
        var itens = ObterCarrinho();

        if (!itens.Any())
        {
            TempData["Erro"] = "Seu carrinho está vazio.";
            return RedirectToAction("Index", "Carrinho");
        }

        return View(new PagamentoViewModel
        {
            Itens = itens
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Finalizar(
        PagamentoViewModel model)
    {
        var itens = ObterCarrinho();

        if (!itens.Any())
        {
            TempData["Erro"] = "Seu carrinho está vazio.";
            return RedirectToAction("Index", "Carrinho");
        }

        if (!new[] { "Pix", "Boleto", "Visa", "Mastercard" }
            .Contains(model.FormaPagamento))
        {
            ModelState.AddModelError(
                "FormaPagamento",
                "Escolha uma forma de pagamento válida.");
        }

        if (!ModelState.IsValid)
        {
            model.Itens = itens;
            return View("Index", model);
        }

        var usuarioId = HttpContext.Session
            .GetInt32("UsuarioId");

        if (!usuarioId.HasValue)
        {
            TempData["Erro"] =
                "Faça login antes de finalizar a compra.";

            return RedirectToAction("Login", "Conta");
        }

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            var pedido = new
            {
                UsuarioId = usuarioId.Value,
                FormaPagamento = model.FormaPagamento,
                Itens = itens.Select(x => new
                {
                    ProdutoId = x.ProdutoId,
                    Quantidade = x.Quantidade
                }).ToList()
            };

            var resposta = await client.PostAsJsonAsync(
                "api/pedidos", pedido);

            if (!resposta.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    "",
                    "Não foi possível finalizar o pedido. " +
                    "Verifique o estoque e tente novamente.");

                model.Itens = itens;
                return View("Index", model);
            }

            using var documento = JsonDocument.Parse(
                await resposta.Content.ReadAsStringAsync());

            var pedidoId = documento.RootElement
                .GetProperty("id").GetInt32();

            HttpContext.Session.Remove("MXForceCarrinho");

            return RedirectToAction(
                "Sucesso", new { id = pedidoId });
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                "",
                "Não foi possível conectar à API.");
        }
        catch (JsonException)
        {
            ModelState.AddModelError(
                "",
                "A API retornou uma resposta inválida.");
        }

        model.Itens = itens;
        return View("Index", model);
    }

    [HttpGet]
    public IActionResult Sucesso(int id)
    {
        if (id <= 0)
            return RedirectToAction("Index", "Home");

        ViewBag.PedidoId = id;
        return View();
    }
}
