
using Microsoft.AspNetCore.Mvc;
using MXForce.MVC.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace MXForce.MVC.Controllers;

public class ContaController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ContaController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // =====================================
    // TELA DE LOGIN
    // =====================================
    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetInt32("UsuarioId").HasValue)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    // =====================================
    // REALIZAR LOGIN
    // =====================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            var resposta = await client.PostAsJsonAsync(
                "api/conta/login",
                new
                {
                    model.Email,
                    model.Senha
                });

            if (resposta.IsSuccessStatusCode)
            {
                using var documento = JsonDocument.Parse(
                    await resposta.Content.ReadAsStringAsync());

                var usuarioId = documento.RootElement
                    .GetProperty("id")
                    .GetInt32();

                var ehAdministrador = documento.RootElement
                    .GetProperty("ehAdministrador")
                    .GetBoolean();

                var token = documento.RootElement
                    .GetProperty("token")
                    .GetString();

                if (string.IsNullOrWhiteSpace(token))
                {
                    ModelState.AddModelError(
                        "",
                        "Não foi possível obter o token de acesso.");

                    return View(model);
                }

                // GUARDAR USUÁRIO LOGADO
                HttpContext.Session.SetInt32(
                    "UsuarioId",
                    usuarioId
                );

                // GUARDAR PERMISSÃO ADMINISTRATIVA
                HttpContext.Session.SetString(
                    "EhAdministrador",
                    ehAdministrador ? "true" : "false"
                );

                // GUARDAR TOKEN JWT
                HttpContext.Session.SetString(
                    "TokenJWT",
                    token
                );

                TempData["Sucesso"] =
                    "Login realizado com sucesso!";

                // ADMINISTRADOR VAI PARA O PAINEL
                if (ehAdministrador)
                {
                    return RedirectToAction(
                        "Index",
                        "Admin"
                    );
                }

                // CLIENTE VAI PARA A LOJA
                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }

            ModelState.AddModelError(
                "",
                "E-mail ou senha incorretos.");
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
        catch (KeyNotFoundException)
        {
            ModelState.AddModelError(
                "",
                "A API não retornou os dados necessários.");
        }

        return View(model);
    }

    // =====================================
    // TELA DE CADASTRO
    // =====================================
    [HttpGet]
    public IActionResult Cadastro()
    {
        if (HttpContext.Session.GetInt32("UsuarioId").HasValue)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    // =====================================
    // REALIZAR CADASTRO
    // =====================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastro(
        CadastroViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            var resposta = await client.PostAsJsonAsync(
                "api/conta/cadastro",
                new
                {
                    model.NomeCompleto,
                    model.Email,
                    model.Cpf,
                    model.Senha
                });

            if (resposta.IsSuccessStatusCode)
            {
                TempData["Sucesso"] =
                    "Cadastro realizado! Faça seu login.";

                return RedirectToAction("Login");
            }

            ModelState.AddModelError(
                "",
                "Não foi possível cadastrar. " +
                "Verifique se o e-mail ou CPF já está cadastrado.");
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                "",
                "Não foi possível conectar à API.");
        }

        return View(model);
    }

    // =====================================
    // SAIR DA CONTA
    // =====================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sair()
    {
        HttpContext.Session.Remove("UsuarioId");
        HttpContext.Session.Remove("EhAdministrador");
        HttpContext.Session.Remove("TokenJWT");

        TempData["Sucesso"] =
            "Você saiu da sua conta com sucesso!";

        return RedirectToAction("Index", "Home");
    }
}
    