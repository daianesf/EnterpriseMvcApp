using EnterpriseMvcApp.Domain.Entidades;

namespace EnterpriseMvcApp.Domain.Interfaces;

public interface IContatoRepository
{
    Task<ContatoCliente> ObterPorIdAsync(int id);
    Task<IEnumerable<ContatoCliente>> ObterTodosAsync();
}
