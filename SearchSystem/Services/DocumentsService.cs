using Microsoft.EntityFrameworkCore;
using SearchSystem.Data;
using SearchSystem.Models;
using SearchSystem.Services.Interfaces;
using SearchSystem.ViewModels.Documets;

namespace SearchSystem.Services
{
    public class DocumentsService : IDocumentsService
    {
        private readonly ArchiveDbContext _dbContext;
        private readonly ILocationsService _locationsService;
        private readonly IFileStorageService _fileStorage;
        public DocumentsService(ArchiveDbContext dbContext, ILocationsService locations, IFileStorageService fileStorage)
        {
            _dbContext = dbContext;
            _locationsService = locations;
            _fileStorage = fileStorage;
        }

        public async Task<PaperDocumetsViewModel> GetPaperAsync(PaperDocumetsViewModel filter)
        {
            var query = _dbContext.Documents.AsNoTracking().Include(x => x.Location).Where(x => !x.IsDigital);

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                string search = filter.Search.Trim();

                query = query.Where(x => EF.Functions.Like(x.Title, $"%{search}%") ||
                                        EF.Functions.Like(x.Description, $"%{search}%"));
            }

            if (filter.DateFrom.HasValue)
            {
                query = query.Where(x => x.DocDate >= filter.DateFrom.Value);
            }

            if (filter.DateTo.HasValue)
            {
                query = query.Where(x => x.DocDate <= filter.DateTo.Value);
            }

            if (filter.LocationId.HasValue)
            {
                query = query.Where(x => x.LocationId == filter.LocationId.Value);
            }

            query = query.OrderByDescending(x => x.DocDate);

            filter.Documents = await query.Select(x => new DocumentsListItemViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Description= x.Description,
                DocDate = x.DocDate,
                Rack = x.Location!.Rack,
                Shelf = x.Location!.Shelf, 
                Box = x.Location!.Box
            }).ToListAsync();

            filter.Locations = await _locationsService.GetSelectListAsync();

            return filter;
        }

        public async Task<DigitalDocumetnsViewModel> GetDigitalAsync(DigitalDocumetnsViewModel filter)
        {
            var query = _dbContext.Documents.AsNoTracking().Where(x => x.IsDigital);

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                string search = filter.Search.Trim();

                query = query.Where(x => EF.Functions.Like(x.Title, $"%{search}%") ||
                                        EF.Functions.Like(x.Description, $"%{search}%"));
            }

            if (filter.DateFrom.HasValue)
            {
                query = query.Where(x => x.DocDate >= filter.DateFrom.Value);
            }

            if (filter.DateTo.HasValue)
            {
                query = query.Where(x => x.DocDate <= filter.DateTo.Value);
            }

            query = query.OrderByDescending(x => x.DocDate);

            filter.Documents = await query.Select(x => new DocumentsListItemViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                DocDate = x.DocDate,
                FilePath = x.FilePath,
                OriginalFileName = x.OriginalFileName
            }).ToListAsync();

            return filter;
        }

        public async Task<CreateEditDocumentViewModel> GetModelAsync()
        {
            return new CreateEditDocumentViewModel
            {
                DocDate = DateTime.Today,
                Locations = await _locationsService.GetSelectListAsync()
            };
        }

        public async Task<CreateEditDocumentViewModel?> GetEditModelAsync(int id)
        {
            var model = await _dbContext.Documents
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new CreateEditDocumentViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    DocDate = x.DocDate,
                    IsDigital = x.IsDigital,
                    ExistingFilePath = x.FilePath,
                    ExistingFileName = x.OriginalFileName,
                    LocationId = x.LocationId
                }).FirstOrDefaultAsync();

            if (model == null) return null;

            model.Locations = await _locationsService.GetSelectListAsync();

            return model;
        }

        public async Task CreateAsync(CreateEditDocumentViewModel model)
        {
            var document = new Documents
            {
                Title = model.Title,
                Description = model.Description,
                DocDate = model.DocDate,
                IsDigital = model.IsDigital
            };

            if (model.IsDigital)
            {
                if (model.File == null)
                    throw new Exception("Не выбран файл.");

                var result = await _fileStorage.SaveAsync(model.File);

                document.FilePath = result.filePath;
                document.OriginalFileName = result.originalFileName;
            }
            else
            {
                document.LocationId = model.LocationId;
            }

            _dbContext.Documents.Add(document);

            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(CreateEditDocumentViewModel model)
        {
            var document = await _dbContext.Documents
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (document == null)
                throw new Exception("Документ не найден.");

            document.Title = model.Title;
            document.Description = model.Description;
            document.DocDate = model.DocDate;
            document.IsDigital = model.IsDigital;

            if (model.IsDigital)
            {
                if (model.File != null)
                {
                    await _fileStorage.DeleteAsync(document.FilePath);

                    var result = await _fileStorage.SaveAsync(model.File);

                    document.FilePath = result.filePath;
                    document.OriginalFileName = result.originalFileName;
                }

                document.LocationId = null;
            }
            else
            {
                await _fileStorage.DeleteAsync(document.FilePath);

                document.FilePath = null;
                document.OriginalFileName = null;

                document.LocationId = model.LocationId;
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var document = await _dbContext.Documents.FirstOrDefaultAsync(x => x.Id == id);

            if (document == null) return;

            await _fileStorage.DeleteAsync(document.FilePath);

            _dbContext.Documents.Remove(document);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<(FileStream Stream, string FileName)?> DownloadAsync(int id)
        {
            var document = await _dbContext.Documents
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (document == null || !document.IsDigital || string.IsNullOrEmpty(document.FilePath))
                return null;

            var stream = await _fileStorage.OpenReadAsync(document.FilePath);

            return (stream, document.OriginalFileName ?? "document");
        }
    }
}
