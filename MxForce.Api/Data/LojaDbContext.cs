
using Microsoft.EntityFrameworkCore;
using MXForce.API.Models;

namespace MXForce.API.Data
{
    public class LojaDbContext : DbContext
    {
        public LojaDbContext(
            DbContextOptions<LojaDbContext> options)
            : base(options)
        {
        }

        // Tabelas do banco de dados
        public DbSet<Produto> Produtos => Set<Produto>();

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        public DbSet<Pedido> Pedidos => Set<Pedido>();

        public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // E-mail único
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // CPF único
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Cpf)
                .IsUnique();

            // Preço dos produtos
            modelBuilder.Entity<Produto>()
                .Property(p => p.Preco)
                .HasPrecision(18, 2);

            // Preço promocional
            modelBuilder.Entity<Produto>()
                .Property(p => p.PrecoPromocional)
                .HasPrecision(18, 2);

            // Valor total do pedido
            modelBuilder.Entity<Pedido>()
                .Property(p => p.ValorTotal)
                .HasPrecision(18, 2);

            // Preço unitário dos itens
            modelBuilder.Entity<ItemPedido>()
                .Property(i => i.PrecoUnitario)
                .HasPrecision(18, 2);

            // Relacionamento: Pedido e Usuário
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Usuario)
                .WithMany()
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento: Item e Pedido
            modelBuilder.Entity<ItemPedido>()
                .HasOne(i => i.Pedido)
                .WithMany(p => p.Itens)
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento: Item e Produto
            modelBuilder.Entity<ItemPedido>()
                .HasOne(i => i.Produto)
                .WithMany()
                .HasForeignKey(i => i.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
