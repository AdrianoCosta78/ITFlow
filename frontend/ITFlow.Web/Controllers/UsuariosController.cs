using Microsoft.AspNetCore.Mvc;

namespace ITFlow.Web.Controllers;

public class UsuariosController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

[HttpGet]
    public IActionResult Editar(int id)
    {
        ViewBag.UsuarioId = id;

        return View();
    }
}