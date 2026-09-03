using Microsoft.AspNetCore.Mvc.Rendering;
using SearchSystem.ViewModels.Documets;
using SearchSystem.ViewModels.Locations;

namespace SearchSystem.Services.Interfaces
{
    public interface ILocationsService
    {
        Task<List<SelectListItem>> GetSelectListAsync();
        Task<LocationsViewModel> GetLocationsAsync(string? search);
        Task<CreateEditLocationViewModel> CreateModelAsync();
        Task<CreateEditLocationViewModel?> GetEditModelAsync(int id);
        Task CreateAsync(CreateEditLocationViewModel model);
        Task UpdateAsync(CreateEditLocationViewModel model);
        Task DeleteAsync(int id);
    }
}
