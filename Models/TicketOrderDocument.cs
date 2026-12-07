using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace завдання2.Models
{
    public class TicketOrderDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("user_id")]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("user")]
        public string User { get; set; } = string.Empty;

        [BsonElement("event_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string EventId { get; set; } = string.Empty;

        [BsonElement("ticket_tier_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TicketTierId { get; set; } = string.Empty;

        [BsonElement("quantity")]
        public int Quantity { get; set; }

        [BsonElement("order_status")]
        [BsonRepresentation(BsonType.String)]
        public OrderStatus OrderStatus { get; set; }

        [BsonElement("ticket_status")]
        [BsonRepresentation(BsonType.String)]
        public TicketStatus TicketStatus { get; set; }

        [BsonElement("reserved_at")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime ReservedAt { get; set; }

        [BsonElement("expires_at")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime ExpiresAt { get; set; }

        [BsonElement("paid_at")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? PaidAt { get; set; }

        [BsonElement("refunded_at")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? RefundedAt { get; set; }

        [BsonElement("promo_code")]
        public string? PromoCode { get; set; }

        [BsonElement("subtotal_price")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal SubtotalPrice { get; set; }

        [BsonElement("service_fee")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal ServiceFee { get; set; }

        [BsonElement("total_price")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal TotalPrice { get; set; }

        [BsonElement("refunded_amount")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal? RefundedAmount { get; set; }

        [BsonElement("refund_transaction_id")]
        public string? RefundTransactionId { get; set; }

        [BsonElement("ticket_codes")]
        public List<string> TicketCodes { get; set; } = new();
    }
}
