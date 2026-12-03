
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MXForce.API.Data;
using MXForce.API.Models;

namespace MXForce.API.Repositories;

public class PedidoRepository
{
    private readonly LojaDbContext _db;

    public PedidoRepository(LojaDbContext db)
    {
        _db = db;
    }

    public async Task<bool> UsuarioExisteAsync(int usuarioId)
    {
        return await _db.Usuarios
            .AnyAsync(u => u.Id == usuarioId);
    }

    public async Task<IDbContextTransaction> IniciarTransacaoAsync()
    {
        return await _db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable);
    }

    public async Task<List<Produto>> BuscarProdutosAsync(
        IEnumerable<int> ids)
    {
        var listaIds = ids.ToList();

        return await _db.Produtos
            .Where(p => listaIds.Contains(p.Id))
            .ToListAsync();
    }

    public async Task<Pedido> SalvarPedidoAsync(Pedido pedido)
    {
        _db.Pedidos.Add(pedido);

        await _db.SaveChangesAsync();

        return pedido;
    }

    public async Task<Pedido?> BuscarPorIdAsync(int id)
    {
        return await _db.Pedidos
            .AsNoTracking()
            .Include(p => p.Itens)
            .ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
