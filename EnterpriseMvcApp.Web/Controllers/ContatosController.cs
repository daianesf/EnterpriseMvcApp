using EnterpriseMvcApp.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseMvcApp.Web.Controllers;

public class ContatosController : Controller
{
    private readonly IContatoService _contatosService;

    public ContatosController(IContatoService contatosService)
    {
        _contatosService = contatosService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Contatos";
        var contatos = await _contatosService.ListarContatosAsync();
        // var model = clientes.Select(MapearParaViewModelLista).ToList();
        return View("~/Views/Contatos/Index.cshtml", contatos);
    }
}
