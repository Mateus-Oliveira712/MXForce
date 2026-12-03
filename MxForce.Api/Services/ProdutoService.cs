
using MXForce.API.Models;
using MXForce.API.Repositories;

namespace MXForce.API.Services;

public class ProdutoService
{
    private readonly ProdutoRepository _repository;

    public ProdutoService(ProdutoRepository repository)
    {
        _repository = repository;
    }

    // =====================================
    // LISTAR PRODUTOS
    // =====================================
    public async Task<List<Produto>> ListarAsync()
    {
        return await _repository.ListarAsync();
    }

    // =====================================
    // BUSCAR PRODUTO POR ID
    // =====================================
    public async Task<Produto?> BuscarPorIdAsync(int id)
    {
        return await _repository.BuscarPorIdAsync(id);
    }

    // =====================================
    // CADASTRAR PRODUTO
    // =====================================
    public async Task<Produto?> CadastrarAsync(
        Produto produto)
    {
        if (string.IsNullOrWhiteSpace(produto.Nome)
            || produto.Preco <= 0
            || produto.Estoque < 0)
        {
            return null;
        }

        return await _repository.CadastrarAsync(produto);
    }

    // =====================================
    // ATUALIZAR PRODUTO
    // =====================================
    public async Task<Produto?> AtualizarAsync(
        int id, Produto produto)
    {
        if (id <= 0
            || string.IsNullOrWhiteSpace(produto.Nome)
            || string.IsNullOrWhiteSpace(produto.Descricao)
            || produto.Preco <= 0
            || produto.Estoque < 0)
        {
            return null;
        }

        if (produto.Categoria != "Equipamentos"
            && produto.Categoria != "Peças")
        {
            return null;
        }

        if (produto.PrecoPromocional.HasValue
            && (produto.PrecoPromocional.Value <= 0
            || produto.PrecoPromocional.Value >= produto.Preco))
        {
            return null;
        }

        if (!Uri.TryCreate(
                produto.ImagemUrl,
                UriKind.Absolute,
                out var imagemUri)
            || (imagemUri.Scheme != Uri.UriSchemeHttp
            && imagemUri.Scheme != Uri.UriSchemeHttps))
        {
            return null;
        }

        return await _repository.AtualizarAsync(
            id, produto);
    }

    // =====================================
    // VERIFICAR PEDIDOS VINCULADOS
    // =====================================
    public async Task<bool> PossuiPedidosAsync(int id)
    {
        return await _repository.PossuiPedidosAsync(id);
    }

    // =====================================
    // EXCLUIR PRODUTO
    // =====================================
    public async Task<bool> ExcluirAsync(int id)
    {
        if (id <= 0)
            return false;

        return await _repository.ExcluirAsync(id);
    }
}
