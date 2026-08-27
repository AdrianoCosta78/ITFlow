using Microsoft.AspNetCore.Mvc;

namespace ITFlow.Web.Controllers;

public class SlaController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
