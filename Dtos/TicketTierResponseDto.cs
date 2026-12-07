using завдання2.Models;

namespace завдання2.Dtos
{
    public class TicketTierResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string EventId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public TicketTierType TierType { get; set; }
        public decimal Price { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
    }
}
