using Microsoft.AspNetCore.Mvc;

namespace ITFlow.Web.Controllers;

public class MasterController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}