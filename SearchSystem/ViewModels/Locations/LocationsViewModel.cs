namespace SearchSystem.ViewModels.Locations
{
    public class LocationsViewModel
    {
        public string? Search { get; set; }
        public List<LocationsListItemViewModel> Locations { get; set; } = new List<LocationsListItemViewModel>();
    }
}
