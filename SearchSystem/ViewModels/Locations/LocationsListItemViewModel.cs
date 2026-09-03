namespace SearchSystem.ViewModels.Locations
{
    public class LocationsListItemViewModel
    {
        public int Id { get; set; }
        public string Rack { get; set; } = string.Empty;
        public string Shelf { get; set; } = string.Empty;
        public string? Box { get; set; }
        public int DocumentsCount { get; set; }
    }
}
