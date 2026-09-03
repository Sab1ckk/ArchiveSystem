using Microsoft.AspNetCore.Mvc.Rendering;

namespace SearchSystem.ViewModels.Documets
{
    public class PaperDocumetsViewModel : DocumentFilterViewModel
    {
        public int? LocationId { get; set; }

        public List<SelectListItem> Locations { get; set; } = new();

        public List<DocumentsListItemViewModel> Documents { get; set; } = new();
    }
}
