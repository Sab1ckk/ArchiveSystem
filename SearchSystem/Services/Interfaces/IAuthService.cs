using SearchSystem.Models;

namespace SearchSystem.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Users?> LoginAsync(string login, string pasword);
    }
}
