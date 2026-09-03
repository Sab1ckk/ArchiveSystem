using System.ComponentModel.DataAnnotations;

namespace SearchSystem.ViewModels
{
    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "Введите логин")]
        [Display(Name = "Логин")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль")]
        [MinLength(6, ErrorMessage = "Минимум 6 символов")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите фамилию")]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите имя")]
        [Display(Name = "Имя")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Отчество")]
        public string MidlleName { get; set; } = string.Empty;

        [Display(Name = "Должность")]
        public string Position { get; set; } = string.Empty;

        [Display(Name = "Роль")]
        public string Role { get; set; } = "User";
    }
}

