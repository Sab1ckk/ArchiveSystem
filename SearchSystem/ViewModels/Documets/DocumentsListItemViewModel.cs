namespace SearchSystem.ViewModels.Documets
{
    public class DocumentsListItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DocDate { get; set; }
        public bool IsDigital { get; set; }
        public string? FilePath { get; set; }
        public string? OriginalFileName { get; set; }
        public string? Rack { get; set; }
        public string? Shelf { get; set; }
        public string? Box { get; set; }
    }
}
