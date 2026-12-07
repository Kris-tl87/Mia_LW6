using System.ComponentModel.DataAnnotations;

namespace завдання2.Dtos
{
    public class RefreshTokenRequestDto
    {
        // Опціональний: якщо не передано у тілі, можна передати через заголовок Authorization: Bearer <token> або оновити за самим RefreshToken
        public string? AccessToken { get; set; }

        [Required(ErrorMessage = "Refresh token є обов'язковим.")]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
