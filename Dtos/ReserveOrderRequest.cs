using System.ComponentModel.DataAnnotations;

namespace завдання2.Dtos
{
    // Тіло запиту POST /api/orders/reserve.
    // Поле User є необов'язковим: якщо не передано, береться з JWT-токена поточного користувача.
    public class ReserveOrderRequest
    {
        [MaxLength(100, ErrorMessage = "Ім'я користувача не може перевищувати 100 символів.")]
        public string? User { get; set; }

        [Required(ErrorMessage = "Код події є обов'язковим.")]
        [RegularExpression("^[0-9a-fA-F]{24}$", ErrorMessage = "Код події повинен бути 24-символьним ідентифікатором (ObjectId).")]
        public string EventId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Код рівня квитка є обов'язковим.")]
        [RegularExpression("^[0-9a-fA-F]{24}$", ErrorMessage = "Код рівня квитка повинен бути 24-символьним ідентифікатором (ObjectId).")]
        public string TicketTierId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Кількість квитків є обов'язковою.")]
        [Range(1, 6, ErrorMessage = "Кількість квитків повинна бути від 1 до 6.")]
        public int Quantity { get; set; }
    }
}
