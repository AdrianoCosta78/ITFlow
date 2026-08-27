using Microsoft.AspNetCore.Mvc;

namespace ITFlow.Web.Controllers;

public class ConfiguracoesController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
