using завдання2.Models;

namespace завдання2.Dtos
{
    public class CreateEventDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public EventStatus EventStatus { get; set; } = EventStatus.Published;
        public DateTime EventDate { get; set; }
        public string Venue { get; set; } = string.Empty;
    }
}
