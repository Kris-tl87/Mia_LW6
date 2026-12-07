using System.ComponentModel.DataAnnotations;

namespace завдання2.Dtos
{
    public class RegisterRequestDto
    {
        [Required(ErrorMessage = "Ім'я користувача є обов'язковим.")]
        [MinLength(2, ErrorMessage = "Ім'я користувача повинно містити щонайменше 2 символи.")]
        [MaxLength(100, ErrorMessage = "Ім'я користувача не може перевищувати 100 символів.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email є обов'язковим.")]
        [EmailAddress(ErrorMessage = "Некоректний формат email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль є обов'язковим.")]
        [MinLength(6, ErrorMessage = "Пароль повинен містити щонайменше 6 символів.")]
        [MaxLength(100, ErrorMessage = "Пароль не може перевищувати 100 символів.")]
        public string Password { get; set; } = string.Empty;
    }
}
