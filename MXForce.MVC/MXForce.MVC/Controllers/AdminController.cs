using Microsoft.AspNetCore.Mvc;
using MXForce.MVC.Models;
using System.Net.Http.Json;
using System.Text.Json;
using System.Net.Http.Headers;
using System.Globalization;
using System.Net;

namespace MXForce.MVC.Controllers;

public class AdminController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AdminController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // VERIFICAR ADMINISTRADOR
    private bool AdministradorLogado()
    {
        var usuarioId =
            HttpContext.Session.GetInt32("UsuarioId");

        var ehAdministrador =
            HttpContext.Session.GetString("EhAdministrador");

        return usuarioId.HasValue &&
               ehAdministrador == "true";
    }

    // PAINEL ADMINISTRATIVO
    [HttpGet]
    public IActionResult Index()
    {
        if (!AdministradorLogado())
            return RedirectToAction("Login", "Conta");

        return View();
    }

    // LISTAR PRODUTOS
    [HttpGet]
    public async Task<IActionResult> Produtos()
    {
        if (!AdministradorLogado())
            return RedirectToAction("Login", "Conta");

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            var produtos = await client
                .GetFromJsonAsync<List<ProdutoViewModel>>(
                    "api/produtos");

            return View(
                (produtos ?? new List<ProdutoViewModel>())
                .OrderBy(p => p.Nome)
                .ToList());
        }
        catch (HttpRequestException)
        {
            TempData["Erro"] =
                "Não foi possível conectar à API de produtos.";
        }
        catch (JsonException)
        {
            TempData["Erro"] =
                "A API retornou dados inválidos.";
        }

        return View(new List<ProdutoViewModel>());
    }

    // CONTROLE DE ESTOQUE
    [HttpGet]
    public async Task<IActionResult> Estoque()
    {
        if (!AdministradorLogado())
            return RedirectToAction("Login", "Conta");

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            var produtos = await client
                .GetFromJsonAsync<List<ProdutoViewModel>>(
                    "api/produtos");

            return View(
                (produtos ?? new List<ProdutoViewModel>())
                .OrderBy(p => p.Nome)
                .ToList());
        }
        catch (HttpRequestException)
        {
            TempData["Erro"] =
                "Não foi possível carregar o estoque.";
        }
        catch (JsonException)
        {
            TempData["Erro"] =
                "A API retornou dados inválidos.";
        }

        return View(new List<ProdutoViewModel>());
    }

    // PRODUTOS EM PROMOÇÃO
    [HttpGet]
    public async Task<IActionResult> Promocoes()
    {
        if (!AdministradorLogado())
            return RedirectToAction("Login", "Conta");

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            var produtos = await client
                .GetFromJsonAsync<List<ProdutoViewModel>>(
                    "api/produtos");

            var promocoes =
                (produtos ?? new List<ProdutoViewModel>())
                .Where(p =>
                    p.PrecoPromocional.HasValue &&
                    p.PrecoPromocional.Value >= 0 &&
                    p.PrecoPromocional.Value < p.Preco)
                .OrderBy(p => p.Nome)
                .ToList();

            return View(promocoes);
        }
        catch (HttpRequestException)
        {
            TempData["Erro"] =
                "Não foi possível conectar à API.";
        }
        catch (JsonException)
        {
            TempData["Erro"] =
                "A API retornou dados inválidos.";
        }

        return View(new List<ProdutoViewModel>());
    }

    // ABRIR TELA DE CADASTRO
    [HttpGet]
    public IActionResult CadastrarProduto()
    {
        if (!AdministradorLogado())
            return RedirectToAction("Login", "Conta");

        return View(new ProdutoViewModel());
    }

    // CONVERTER VALORES MONETÁRIOS
    private bool ConverterPreco(
        string? valor,
        out decimal resultado)
    {
        resultado = 0;

        if (string.IsNullOrWhiteSpace(valor))
            return false;

        valor = valor.Trim().Replace(",", ".");

        return decimal.TryParse(
            valor,
            NumberStyles.AllowDecimalPoint |
            NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,
            out resultado);
    }

    // VALIDAR DADOS DO PRODUTO
    private void ValidarProduto(ProdutoViewModel model)
    {
        var precoTexto =
            Request.Form["Preco"].ToString();

        var promocaoTexto =
            Request.Form["PrecoPromocional"].ToString();

        ModelState.Remove("Preco");
        ModelState.Remove("PrecoPromocional");

        if (ConverterPreco(precoTexto, out decimal preco))
        {
            model.Preco = preco;
        }
        else
        {
            ModelState.AddModelError(
                "Preco",
                "Informe um preço válido.");
        }

        model.PrecoPromocional = null;

        if (!string.IsNullOrWhiteSpace(promocaoTexto))
        {
            if (ConverterPreco(
                promocaoTexto,
                out decimal promocao))
            {
                model.PrecoPromocional = promocao;
            }
            else
            {
                ModelState.AddModelError(
                    "PrecoPromocional",
                    "Informe um preço promocional válido.");
            }
        }

        if (string.IsNullOrWhiteSpace(model.Nome))
        {
            ModelState.AddModelError(
                "Nome",
                "Informe o nome do produto.");
        }

        if (string.IsNullOrWhiteSpace(model.Descricao))
        {
            ModelState.AddModelError(
                "Descricao",
                "Informe a descrição do produto.");
        }

        if (model.Categoria != "Equipamentos" &&
            model.Categoria != "Peças")
        {
            ModelState.AddModelError(
                "Categoria",
                "Selecione uma categoria válida.");
        }

        if (model.Preco <= 0)
        {
            ModelState.AddModelError(
                "Preco",
                "O preço deve ser maior que zero.");
        }

        if (model.PrecoPromocional.HasValue &&
            (model.PrecoPromocional.Value <= 0 ||
             model.PrecoPromocional.Value >= model.Preco))
        {
            ModelState.AddModelError(
                "PrecoPromocional",
                "O preço promocional deve ser positivo " +
                "e menor que o preço normal.");
        }

        if (model.Estoque < 0)
        {
            ModelState.AddModelError(
                "Estoque",
                "O estoque não pode ser negativo.");
        }

        if (!Uri.TryCreate(
                model.ImagemUrl,
                UriKind.Absolute,
                out var imagemUri) ||
            (imagemUri.Scheme != Uri.UriSchemeHttp &&
             imagemUri.Scheme != Uri.UriSchemeHttps))
        {
            ModelState.AddModelError(
                "ImagemUrl",
                "Informe uma URL de imagem válida.");
        }
    }

    // ENCERRAR SESSÃO EXPIRADA
    private IActionResult SessaoExpirada()
    {
        HttpContext.Session.Remove("UsuarioId");
        HttpContext.Session.Remove("EhAdministrador");
        HttpContext.Session.Remove("TokenJWT");

        TempData["Erro"] =
            "Sua sessão expirou. Faça login novamente.";

        return RedirectToAction("Login", "Conta");
    }

    // CADASTRAR PRODUTO
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CadastrarProduto(
        ProdutoViewModel model)
    {
        if (!AdministradorLogado())
            return RedirectToAction("Login", "Conta");

        var token =
            HttpContext.Session.GetString("TokenJWT");

        if (string.IsNullOrWhiteSpace(token))
            return SessaoExpirada();

        ValidarProduto(model);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", token);

            var resposta = await client.PostAsJsonAsync(
                "api/produtos",
                new
                {
                    Nome = model.Nome.Trim(),
                    Descricao = model.Descricao.Trim(),
                    model.Categoria,
                    model.Preco,
                    model.PrecoPromocional,
                    model.Estoque,
                    ImagemUrl = model.ImagemUrl.Trim()
                });

            if (resposta.IsSuccessStatusCode)
            {
                TempData["Sucesso"] =
                    "Produto cadastrado com sucesso!";

                return RedirectToAction("Produtos");
            }

            if (resposta.StatusCode ==
                HttpStatusCode.Unauthorized)
            {
                return SessaoExpirada();
            }

            if (resposta.StatusCode ==
                HttpStatusCode.Forbidden)
            {
                ModelState.AddModelError(
                    "",
                    "Você não possui permissão para cadastrar produtos.");

                return View(model);
            }

            ModelState.AddModelError(
                "",
                "Não foi possível cadastrar o produto. " +
                "Verifique os dados informados.");
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                "",
                "Não foi possível conectar à API.");
        }

        return View(model);
    }

    // ABRIR TELA DE EDIÇÃO
    [HttpGet]
    public async Task<IActionResult> EditarProduto(int id)
    {
        if (!AdministradorLogado())
            return RedirectToAction("Login", "Conta");

        if (id <= 0)
            return RedirectToAction("Produtos");

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            var resposta = await client.GetAsync(
                $"api/produtos/{id}");

            if (resposta.StatusCode ==
                HttpStatusCode.NotFound)
            {
                TempData["Erro"] =
                    "Produto não encontrado.";

                return RedirectToAction("Produtos");
            }

            if (!resposta.IsSuccessStatusCode)
            {
                TempData["Erro"] =
                    "Não foi possível carregar o produto.";

                return RedirectToAction("Produtos");
            }

            var produto = await resposta.Content
                .ReadFromJsonAsync<ProdutoViewModel>();

            if (produto == null)
            {
                TempData["Erro"] =
                    "Produto não encontrado.";

                return RedirectToAction("Produtos");
            }

            return View(produto);
        }
        catch (HttpRequestException)
        {
            TempData["Erro"] =
                "Não foi possível conectar à API.";
        }
        catch (JsonException)
        {
            TempData["Erro"] =
                "A API retornou dados inválidos.";
        }

        return RedirectToAction("Produtos");
    }

    // SALVAR ALTERAÇÕES DO PRODUTO
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarProduto(
        int id, ProdutoViewModel model)
    {
        if (!AdministradorLogado())
            return RedirectToAction("Login", "Conta");

        if (id <= 0 || id != model.Id)
        {
            TempData["Erro"] =
                "Identificação do produto inválida.";

            return RedirectToAction("Produtos");
        }

        var token =
            HttpContext.Session.GetString("TokenJWT");

        if (string.IsNullOrWhiteSpace(token))
            return SessaoExpirada();

        ValidarProduto(model);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", token);

            var resposta = await client.PutAsJsonAsync(
                $"api/produtos/{id}",
                new
                {
                    Id = id,
                    Nome = model.Nome.Trim(),
                    Descricao = model.Descricao.Trim(),
                    model.Categoria,
                    model.Preco,
                    model.PrecoPromocional,
                    model.Estoque,
                    ImagemUrl = model.ImagemUrl.Trim()
                });

            if (resposta.IsSuccessStatusCode)
            {
                TempData["Sucesso"] =
                    "Produto atualizado com sucesso!";

                return RedirectToAction("Produtos");
            }

            if (resposta.StatusCode ==
                HttpStatusCode.Unauthorized)
            {
                return SessaoExpirada();
            }

            if (resposta.StatusCode ==
                HttpStatusCode.Forbidden)
            {
                ModelState.AddModelError(
                    "",
                    "Você não possui permissão para editar produtos.");

                return View(model);
            }

            if (resposta.StatusCode ==
                HttpStatusCode.NotFound)
            {
                TempData["Erro"] =
                    "Produto não encontrado.";

                return RedirectToAction("Produtos");
            }

            ModelState.AddModelError(
                "",
                "Não foi possível atualizar o produto. " +
                "Verifique os dados informados.");
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                "",
                "Não foi possível conectar à API.");
        }

        return View(model);
    }

    // EXCLUIR PRODUTO
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirProduto(int id)
    {
        if (!AdministradorLogado())
            return RedirectToAction("Login", "Conta");

        if (id <= 0)
        {
            TempData["Erro"] =
                "Código do produto inválido.";

            return RedirectToAction("Produtos");
        }

        var token =
            HttpContext.Session.GetString("TokenJWT");

        if (string.IsNullOrWhiteSpace(token))
            return SessaoExpirada();

        try
        {
            var client = _httpClientFactory
                .CreateClient("MXForceAPI");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", token);

            using var resposta = await client.DeleteAsync(
                $"api/produtos/{id}");

            if (resposta.IsSuccessStatusCode)
            {
                TempData["Sucesso"] =
                    "Produto excluído com sucesso!";
            }
            else if (resposta.StatusCode ==
                     HttpStatusCode.Unauthorized)
            {
                return SessaoExpirada();
            }
            else if (resposta.StatusCode ==
                     HttpStatusCode.Forbidden)
            {
                TempData["Erro"] =
                    "Você não possui permissão para excluir produtos.";
            }
            else if (resposta.StatusCode ==
                     HttpStatusCode.NotFound)
            {
                TempData["Erro"] =
                    "Produto não encontrado.";
            }
            else if (resposta.StatusCode ==
                     HttpStatusCode.Conflict)
            {
                TempData["Erro"] =
                    "Não foi possível excluir o produto. " +
                    "Ele pode estar vinculado a pedidos " +
                    "ou possuir restrições no banco de dados.";
            }
            else
            {
                TempData["Erro"] =
                    "Não foi possível excluir o produto.";
            }
        }
        catch (HttpRequestException)
        {
            TempData["Erro"] =
                "Não foi possível conectar à API.";
        }
        catch (TaskCanceledException)
        {
            TempData["Erro"] =
                "A API demorou para responder. " +
                "Confira a lista de produtos antes de tentar novamente.";
        }

        return RedirectToAction("Produtos");
    }
}