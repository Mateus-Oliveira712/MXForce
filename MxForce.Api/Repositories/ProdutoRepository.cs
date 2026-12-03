
using Microsoft.EntityFrameworkCore;
using MXForce.API.Data;
using MXForce.API.Models;

namespace MXForce.API.Repositories;

public class ProdutoRepository
{
    private readonly LojaDbContext _db;

    public ProdutoRepository(LojaDbContext db)
    {
        _db = db;
    }

    // =====================================
    // LISTAR PRODUTOS
    // =====================================
    public async Task<List<Produto>> ListarAsync()
    {
        return await _db.Produtos.ToListAsync();
    }

    // =====================================
    // BUSCAR PRODUTO POR ID
    // =====================================
    public async Task<Produto?> BuscarPorIdAsync(int id)
    {
        return await _db.Produtos.FindAsync(id);
    }

    // =====================================
    // CADASTRAR PRODUTO
    // =====================================
    public async Task<Produto> CadastrarAsync(Produto produto)
    {
        _db.Produtos.Add(produto);

        await _db.SaveChangesAsync();

        return produto;
    }

    // =====================================
    // ATUALIZAR PRODUTO
    // =====================================
    public async Task<Produto?> AtualizarAsync(
        int id, Produto produto)
    {
        var produtoExistente =
            await _db.Produtos.FindAsync(id);

        if (produtoExistente == null)
            return null;

        produtoExistente.Nome = produto.Nome;
        produtoExistente.Descricao = produto.Descricao;
        produtoExistente.Categoria = produto.Categoria;
        produtoExistente.Preco = produto.Preco;
        produtoExistente.PrecoPromocional =
            produto.PrecoPromocional;
        produtoExistente.Estoque = produto.Estoque;
        produtoExistente.ImagemUrl = produto.ImagemUrl;

        await _db.SaveChangesAsync();

        return produtoExistente;
    }

    // =====================================
    // VERIFICAR SE PRODUTO POSSUI PEDIDOS
    // =====================================
    public async Task<bool> PossuiPedidosAsync(int id)
    {
        return await _db.ItensPedido
            .AnyAsync(i => i.ProdutoId == id);
    }

    // =====================================
    // EXCLUIR PRODUTO
    // =====================================
    public async Task<bool> ExcluirAsync(int id)
    {
        var produto =
            await _db.Produtos.FindAsync(id);

        if (produto == null)
            return false;

        // PROTEGER HISTÓRICO DE COMPRAS
        if (await PossuiPedidosAsync(id))
            return false;

        _db.Produtos.Remove(produto);

        try
        {
            await _db.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException)
        {
            _db.Entry(produto).State =
                EntityState.Unchanged;

            return false;
        }
    }
}
