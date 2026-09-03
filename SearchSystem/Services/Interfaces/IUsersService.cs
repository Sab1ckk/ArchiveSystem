using SearchSystem.ViewModels;

namespace SearchSystem.Services.Interfaces
{
    public interface IUsersService
    {
        Task<List<UsersListItemViewModel>> GetAllAsync();
        Task<CreateUserViewModel?> GetCreateModelAsync();
        Task CreateAsync(CreateUserViewModel model);

        Task<EditUserViewModel?> GetByIdAsync(int id);
        Task UpdateAsync(EditUserViewModel model);
        Task DeleteAsync(int id, int currentUserId);
    }
}
