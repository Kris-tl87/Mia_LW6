using System.ComponentModel.DataAnnotations;
using завдання2.Models;

namespace завдання2.Dtos
{
    // Тіло запиту PUT /api/events/{id}/status
    public class UpdateEventStatusRequest
    {
        [EnumDataType(typeof(EventStatus), ErrorMessage = "Статус події повинен бути дійсним значенням EventStatus.")]
        public EventStatus EventStatus { get; set; }
    }
}
