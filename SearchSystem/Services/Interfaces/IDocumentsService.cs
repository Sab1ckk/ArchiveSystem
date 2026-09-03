using SearchSystem.ViewModels.Documets;

namespace SearchSystem.Services.Interfaces
{
    public interface IDocumentsService
    {
        Task<PaperDocumetsViewModel> GetPaperAsync(PaperDocumetsViewModel filter);
        Task<DigitalDocumetnsViewModel> GetDigitalAsync(DigitalDocumetnsViewModel filter);
        Task<CreateEditDocumentViewModel> GetModelAsync();
        Task<CreateEditDocumentViewModel?> GetEditModelAsync(int id);
        Task CreateAsync(CreateEditDocumentViewModel model);
        Task UpdateAsync(CreateEditDocumentViewModel model);
        Task DeleteAsync(int id);
        Task<(FileStream Stream, string FileName)?> DownloadAsync(int id);
    }
}
