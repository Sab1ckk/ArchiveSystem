namespace SearchSystem.Services.Interfaces
{
    public interface IFileStorageService
    {
        Task<(string filePath, string originalFileName)> SaveAsync(IFormFile filePath);
        Task DeleteAsync(string? filePath);
        Task<FileStream> OpenReadAsync(string filePath);
    }
}
