using System.ComponentModel.DataAnnotations.Schema;

namespace SearchSystem.Models
{
    public class Users //Пользователи системы с ролевой моделью
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MidlleName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Role { get; set; } = "User";

        [NotMapped]
        public string FullName => $"{LastName} {FirstName} {MidlleName}";
    }
}
