
using MXForce.API.DTOs;
using MXForce.API.Models;
using MXForce.API.Repositories;

namespace MXForce.API.Services;

public class PedidoService
{
    private readonly PedidoRepository _repository;

    public PedidoService(PedidoRepository repository)
    {
        _repository = repository;
    }

    public async Task<(Pedido? Pedido, string? Erro)> CriarAsync(
        CriarPedidoDto dto)
    {
        // VERIFICAR USUÁRIO
        var usuarioExiste = await _repository
            .UsuarioExisteAsync(dto.UsuarioId);

        if (!usuarioExiste)
            return (null, "Usuário não encontrado.");

        // VERIFICAR ITENS
        if (dto.Itens == null || dto.Itens.Count == 0)
            return (null, "Pedido sem produtos.");

        // VALIDAR PAGAMENTO
        var formas = new[]
        {
            "Pix", "Boleto", "Visa", "Mastercard"
        };

        var forma = formas.FirstOrDefault(f =>
            f.Equals(
                dto.FormaPagamento,
                StringComparison.OrdinalIgnoreCase));

        if (forma == null)
            return (null, "Pagamento inválido.");

        // AGRUPAR QUANTIDADES
        var quantidades = dto.Itens
            .GroupBy(i => i.ProdutoId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(i => (long)i.Quantidade)
            );

        // VALIDAR QUANTIDADES
        if (quantidades.Values.Any(q => q <= 0 || q > 100))
            return (null, "Quantidade inválida.");

        // INICIAR TRANSAÇÃO
        await using var transacao =
            await _repository.IniciarTransacaoAsync();

        // BUSCAR PRODUTOS
        var produtos = await _repository
            .BuscarProdutosAsync(quantidades.Keys);

        if (produtos.Count != quantidades.Count)
            return (null, "Produto não encontrado.");

        // CRIAR PEDIDO
        var pedido = new Pedido
        {
            UsuarioId = dto.UsuarioId,
            FormaPagamento = forma,
            Status = "Pagamento simulado aprovado"
        };

        // PROCESSAR PRODUTOS
        foreach (var produto in produtos)
        {
            int quantidade = (int)quantidades[produto.Id];

            if (produto.Estoque < quantidade)
            {
                return (
                    null,
                    $"Estoque insuficiente: {produto.Nome}"
                );
            }

            var preco = produto.PrecoPromocional
                ?? produto.Preco;

            if (preco <= 0)
                return (null, "Preço inválido.");

            // ATUALIZAR ESTOQUE
            produto.Estoque -= quantidade;

            // ADICIONAR ITEM AO PEDIDO
            pedido.Itens.Add(new ItemPedido
            {
                ProdutoId = produto.Id,
                Quantidade = quantidade,
                PrecoUnitario = preco
            });

            // CALCULAR TOTAL
            pedido.ValorTotal += preco * quantidade;
        }

        // SALVAR PEDIDO
        await _repository.SalvarPedidoAsync(pedido);

        // CONFIRMAR TRANSAÇÃO
        await transacao.CommitAsync();

        return (pedido, null);
    }

    public async Task<Pedido?> BuscarPorIdAsync(int id)
    {
        return await _repository.BuscarPorIdAsync(id);
    }
}
