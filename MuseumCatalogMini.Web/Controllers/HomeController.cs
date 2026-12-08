using Microsoft.AspNetCore.Mvc;

namespace MuseumCatalogMini.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Museums");
    }
}