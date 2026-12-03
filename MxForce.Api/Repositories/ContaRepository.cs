
using Microsoft.EntityFrameworkCore;
using MXForce.API.Data;
using MXForce.API.Models;

namespace MXForce.API.Repositories;

public class ContaRepository
{
    private readonly LojaDbContext _db;

    public ContaRepository(LojaDbContext db)
    {
        _db = db;
    }

    public async Task<bool> EmailOuCpfExisteAsync(
        string email, string cpf)
    {
        return await _db.Usuarios.AnyAsync(u =>
            u.Email == email || u.Cpf == cpf);
    }

    public async Task<Usuario?> BuscarPorEmailAsync(
        string email)
    {
        return await _db.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<Usuario> CadastrarAsync(
        Usuario usuario)
    {
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        return usuario;
    }
}
