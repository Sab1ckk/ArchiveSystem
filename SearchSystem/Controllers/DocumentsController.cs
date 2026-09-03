using Microsoft.AspNetCore.Mvc;
using SearchSystem.Services;
using SearchSystem.Services.Interfaces;
using SearchSystem.ViewModels.Documets;


namespace SearchSystem.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly IDocumentsService _documentService;

        public DocumentsController(IDocumentsService documentService)
        {
            _documentService = documentService;
        }

        private IActionResult RedirectToLocal(string? returnUrl, string defaultAction = nameof(Digital))
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(defaultAction);
        }

        [HttpGet]
        public async Task<IActionResult> Paper(PaperDocumetsViewModel filter)
        {
            var model = await _documentService.GetPaperAsync(filter);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Digital(DigitalDocumetnsViewModel filter)
        {
            var model = await _documentService.GetDigitalAsync(filter);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await _documentService.GetModelAsync();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEditDocumentViewModel model, string? returnUrl = null)
        {
            await _documentService.CreateAsync(model);

            return RedirectToLocal(returnUrl);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _documentService.GetEditModelAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View("Create", model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CreateEditDocumentViewModel model, string? returnUrl = null)
        {
            await _documentService.UpdateAsync(model);

            return RedirectToLocal(returnUrl);
        }


        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            var result = await _documentService.DownloadAsync(id);

            if (result == null)
                return NotFound();

            return File(
                result.Value.Stream,
                "application/octet-stream",
                result.Value.FileName);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, string? returnUrl = null)
        {
            await _documentService.DeleteAsync(id);

            return RedirectToLocal(returnUrl);
        }
    }
}
