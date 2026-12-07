namespace завдання2.Models
{
    public class TicketOrder
    {
        public string ID { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public string EventId { get; set; } = string.Empty;
        public string TicketTierId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
        public TicketStatus TicketStatus { get; set; } = TicketStatus.Pending;
        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime? RefundedAt { get; set; }
        public string? PromoCode { get; set; }
        public decimal SubtotalPrice { get; set; }
        public decimal ServiceFee { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal? RefundedAmount { get; set; }
        public string? RefundTransactionId { get; set; }

        public List<string> TicketCodes { get; set; } = new();
    }
}
