using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SearchSystem.ViewModels.Documets
{
    public class CreateEditDocumentViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Название")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Дата документа")]
        [DataType(DataType.Date)]
        public DateTime DocDate { get; set; } = DateTime.Today;

        [Display(Name = "Электронный документ")]
        public bool IsDigital { get; set; }

        public IFormFile? File { get; set; }

        public string? ExistingFilePath { get; set; }

        public string? ExistingFileName { get; set; }

        [Display(Name = "Место хранения")]
        public int? LocationId { get; set; }

        public List<SelectListItem> Locations { get; set; } = new();

        public string? ReturnUrl { get; set; } = string.Empty;
    }
}
