using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SearchSystem.Data;
using SearchSystem.Services.Interfaces;
using SearchSystem.ViewModels.Locations;
using SearchSystem.Models;

namespace SearchSystem.Services
{
    public class LocationsService : ILocationsService
    {
        private readonly ArchiveDbContext _dbContext;
        public LocationsService(ArchiveDbContext context) { _dbContext = context; }

        private static string Normalize(string value)
        {
            return value.Trim().ToUpperInvariant();
        }

        public async Task<List<SelectListItem>> GetSelectListAsync()
        {
            return await _dbContext.Locations.AsNoTracking().
                OrderBy(i => i.Rack).ThenBy(s => s.Shelf).ThenBy(b => b.Box)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = string.IsNullOrWhiteSpace(x.Box)
                        ? $"Стеллаж {x.Rack} → Полка {x.Shelf}" 
                        : $"Стеллаж {x.Rack} → Полка {x.Shelf} → Коробка {x.Box}"
                }).ToListAsync();
        }

        public async Task<LocationsViewModel> GetLocationsAsync(string? search)
        {
            var query = _dbContext.Locations.AsNoTracking();
                
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                     EF.Functions.Like(x.Rack, $"%{search}%") ||
                     EF.Functions.Like(x.Shelf, $"%{search}%") ||
                     (x.Box != null && EF.Functions.Like(x.Box, $"%{search}%")));
            }

            query = query.OrderBy(x => x.Rack).ThenBy(x => x.Shelf).ThenBy(x => x.Box);

            var locations = await query.Select(x => new LocationsListItemViewModel
            {
                Id = x.Id,
                Rack = x.Rack,
                Shelf = x.Shelf,
                Box = x.Box,
                DocumentsCount = x.Documents.Count,
            }).ToListAsync();

            return new LocationsViewModel
            {
                Search = search,
                Locations = locations,
            };
        }

        public async Task<CreateEditLocationViewModel> CreateModelAsync()
        {
            return new CreateEditLocationViewModel();
        }

        public async Task<CreateEditLocationViewModel?> GetEditModelAsync(int id)
        {
            return await _dbContext.Locations.AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new CreateEditLocationViewModel
                {
                    Id = x.Id,
                    Rack = x.Rack,
                    Shelf = x.Shelf,
                    Box = x.Box,
                }).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(CreateEditLocationViewModel model)
        {
            if (await _dbContext.Locations
                .AnyAsync(x => x.Rack == model.Rack && x.Shelf == model.Shelf && x.Box == model.Box))
                throw new InvalidOperationException("Такое место хранения уже есть");

            var location = new Location
            {
                Rack =  Normalize(model.Rack),
                Shelf = Normalize(model.Shelf),
                Box = string.IsNullOrWhiteSpace(model.Box) ? null : Normalize(model.Box)
            };

            _dbContext.Locations.Add(location);

            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(CreateEditLocationViewModel model)
        {
            var location = await _dbContext.Locations.FirstOrDefaultAsync(x => x.Id == model.Id);

            if (location == null) throw new Exception("Место хранения не найдено");

            if (await _dbContext.Locations.AnyAsync(x => 
                x.Id != model.Id && 
                x.Rack == model.Rack && 
                x.Shelf == model.Shelf && 
                x.Box == model.Box))
                throw new InvalidOperationException("Такое место хранения уже есть");

            location.Rack = Normalize(model.Rack);
            location.Shelf = Normalize(model.Shelf);
            location.Box = string.IsNullOrWhiteSpace(model.Box) ? null : Normalize(model.Box);

            await _dbContext.SaveChangesAsync();

        }

        public async Task DeleteAsync(int id)
        {
            bool hasDoc = await _dbContext.Documents.AnyAsync(x => x.LocationId == id);

            if (hasDoc) throw new Exception("Невозможно удалить место хранения пока на нем есть документы");

            var location = await _dbContext.Locations.FirstOrDefaultAsync(x => x.Id == id);

            if (location == null) return;

            _dbContext.Locations.Remove(location);

            await _dbContext.SaveChangesAsync();

        }
    }
}
