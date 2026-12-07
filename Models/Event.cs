namespace завдання2.Models
{
    public class Event
    {
        public string ID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public EventStatus EventStatus { get; set; }
        public DateTime EventDate { get; set; }
        public string Venue { get; set; } = string.Empty;
    }
}
