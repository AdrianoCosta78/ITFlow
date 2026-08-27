using Microsoft.AspNetCore.Mvc;

namespace ITFlow.Web.Controllers;

public class EquipesController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
