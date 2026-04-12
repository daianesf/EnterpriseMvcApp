using EnterpriseMvcApp.Domain.Entidades;

namespace EnterpriseMvcApp.Application.Services;

public interface IContatoService
{
    Task<ContatoCliente> ObterContatoPorIdAsync(int id);
    Task<IEnumerable<ContatoCliente>> ListarContatosAsync();
}
