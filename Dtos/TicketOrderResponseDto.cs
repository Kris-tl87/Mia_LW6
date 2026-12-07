using завдання2.Models;

namespace завдання2.Dtos
{
    public class TicketOrderResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public string EventId { get; set; } = string.Empty;
        public string TicketTierId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public TicketStatus TicketStatus { get; set; }
        public DateTime ReservedAt { get; set; }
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
