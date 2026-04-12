using EnterpriseMvcApp.Domain.Entidades;
using EnterpriseMvcApp.Domain.Interfaces;

namespace EnterpriseMvcApp.Application.Services;

public class ContatoService : IContatoService
{
    private readonly IContatoRepository _contatoRepository;

    public ContatoService(IContatoRepository ContatoRepository)
    {
        _contatoRepository = ContatoRepository;
    }

    public Task<IEnumerable<ContatoCliente>> ListarContatosAsync()
    {
        return _contatoRepository.ObterTodosAsync();
    }

    public Task<ContatoCliente> ObterContatoPorIdAsync(int id)
    {
        return _contatoRepository.ObterPorIdAsync(id);
    }
}
