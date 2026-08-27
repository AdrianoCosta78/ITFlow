using Microsoft.AspNetCore.Mvc;

namespace ITFlow.Web.Controllers;

public class RelatoriosController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
