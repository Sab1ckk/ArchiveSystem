using System.ComponentModel.DataAnnotations;

namespace SearchSystem.ViewModels.Documets
{
    public class DocumentFilterViewModel
    {
        [Display(Name="Поиск")]
        public string? Search { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Начало диапазона дат")]
        public DateTime? DateFrom { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Конец диапазона дат")]
        public DateTime? DateTo { get; set; }
        [Display(Name = "Страница")]
        public int Page { get; set; } = 1;
        [Display(Name = "Размер страницы")]
        public int PageSize { get; set; } = 20;
    }
}
