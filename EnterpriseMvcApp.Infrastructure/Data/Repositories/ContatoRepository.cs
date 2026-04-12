using EnterpriseMvcApp.Domain.Entidades;
using EnterpriseMvcApp.Domain.Interfaces;
using EnterpriseMvcApp.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseMvcApp.Infrastructure.Data.Repositories;

public class ContatoRepository : IContatoRepository
{
    private readonly AplicacaoDbContext _context;

    public ContatoRepository(AplicacaoDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ContatoCliente>> ObterTodosAsync()
    {
        return await _context.ContatosCliente
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<ContatoCliente> ObterPorIdAsync(int id)
    {
        var contato = await _context.ContatosCliente.FirstOrDefaultAsync(c => c.Id == id);
        return contato ?? throw new KeyNotFoundException($"Contato com ID {id} não foi encontrado.");
    }

}
