using System.ComponentModel.DataAnnotations.Schema;

namespace SearchSystem.ViewModels
{
    public class UsersListItemViewModel
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MidlleName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
