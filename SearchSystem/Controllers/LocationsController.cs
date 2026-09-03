using Microsoft.AspNetCore.Mvc;
using SearchSystem.Services.Interfaces;
using SearchSystem.ViewModels.Locations;

namespace SearchSystem.Controllers
{
    public class LocationsController : Controller
    {
        public readonly ILocationsService _locationsService;

        public LocationsController(ILocationsService locationsService)
        {
            _locationsService = locationsService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            var model = await _locationsService.GetLocationsAsync(search);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(await _locationsService.CreateModelAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEditLocationViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await _locationsService.CreateAsync(model);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _locationsService.GetEditModelAsync(id);

            if (model == null) return NotFound();

            return View("Create", model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CreateEditLocationViewModel model)
        {
            if (!ModelState.IsValid) return View("Create", model);

            await _locationsService.UpdateAsync(model);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost] 
        public async Task<IActionResult> Delete(int id)
        {
            await _locationsService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
