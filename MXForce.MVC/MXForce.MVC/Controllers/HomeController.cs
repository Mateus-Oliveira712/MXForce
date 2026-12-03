
using Microsoft.AspNetCore.Mvc;
using MXForce.MVC.Models;

namespace MXForce.MVC.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory
            .CreateClient("MXForceAPI");

        try
        {
            var produtos = await client
                .GetFromJsonAsync<List<ProdutoViewModel>>(
                    "api/produtos");

            return View(produtos ??
                new List<ProdutoViewModel>());
        }
        catch (HttpRequestException)
        {
            ViewBag.Erro =
                "Não foi possível conectar à API.";

            return View(new List<ProdutoViewModel>());
        }
        catch (System.Text.Json.JsonException)
        {
            ViewBag.Erro =
                "A API retornou dados inválidos.";

            return View(new List<ProdutoViewModel>());
        }
    }
}
