using System.ComponentModel.DataAnnotations;

namespace SearchSystem.ViewModels.Locations
{
    public class CreateEditLocationViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Стеллаж")]
        public string Rack { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Полка")]
        public string Shelf { get; set; } = string.Empty;

        [Display(Name = "Коробка")]
        public string? Box { get; set; }
    }
}
