using System.ComponentModel.DataAnnotations;
using завдання2.Models;

namespace завдання2.Dtos
{
    public class UpdateTicketTierDto
    {
        [Required(ErrorMessage = "Код події є обов'язковим.")]
        [RegularExpression("^[0-9a-fA-F]{24}$", ErrorMessage = "Код події повинен бути 24-символьним ідентифікатором (ObjectId).")]
        public string EventId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Назва категорії квитків є обов'язковою.")]
        [MinLength(2, ErrorMessage = "Назва категорії повинна містити щонайменше 2 символи.")]
        [MaxLength(100, ErrorMessage = "Назва категорії не може перевищувати 100 символів.")]
        public string Name { get; set; } = string.Empty;

        [EnumDataType(typeof(TicketTierType), ErrorMessage = "Тип категорії повинен бути дійсним значенням TicketTierType.")]
        public TicketTierType TierType { get; set; }

        [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Ціна квитка не може бути від'ємною.")]
        public decimal Price { get; set; }

        [Range(1, 1000000, ErrorMessage = "Загальна кількість місць повинна бути більшою за 0.")]
        public int TotalSeats { get; set; }

        [Range(0, 1000000, ErrorMessage = "Кількість доступних місць не може бути від'ємною.")]
        public int AvailableSeats { get; set; }
    }
}
