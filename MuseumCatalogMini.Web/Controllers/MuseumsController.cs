using Microsoft.AspNetCore.Mvc;
using MuseumCatalogMini.Services.Contracts;
using MuseumCatalogMini.Web.Models.Museums;

namespace MuseumCatalogMini.Web.Controllers;

public class MuseumsController : Controller
{
    private readonly IMuseumService _museumService;

    public MuseumsController(IMuseumService museumService)
    {
        _museumService = museumService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var vm = new MuseumsIndexViewModel
        {
            Museums = await _museumService.GetAll()
        };

        return View(vm);
    }
}
