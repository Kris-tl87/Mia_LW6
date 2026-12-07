namespace завдання2.Models
{
    public class TicketTier
    {
        public string ID { get; set; } = string.Empty;
        public string EventId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public TicketTierType TierType { get; set; }
        public decimal Price { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
    }
}
