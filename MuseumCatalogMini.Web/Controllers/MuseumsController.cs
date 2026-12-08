using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MuseumCatalogMini.Services.Contracts;
using MuseumCatalogMini.Services.DTOs.Museums;
using MuseumCatalogMini.Web.Models.Museums;

namespace MuseumCatalogMini.Web.Controllers;

public class MuseumsController : Controller
{
    private readonly IMuseumService _museumService;
    private readonly IMapper _mapper;

    public MuseumsController(IMuseumService museumService, IMapper mapper)
    {
        _museumService = museumService;
        _mapper = mapper;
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

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MuseumCreateViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(MuseumCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (await _museumService.NameExistsAsync(model.Name.Trim(), model.Region.Trim()))
        {
            ModelState.AddModelError(
                string.Empty,
                "Музей с това име в тази област вече съществува.");
            return View(model);
        }

        var dto = _mapper.Map<MuseumCreateDto>(model);
        await _museumService.CreateAsync(dto);

        return RedirectToAction(nameof(Index));
    }
}