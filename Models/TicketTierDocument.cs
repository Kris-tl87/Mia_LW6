using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace завдання2.Models
{
    public class TicketTierDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("event_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string EventId { get; set; } = string.Empty;

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("tier_type")]
        [BsonRepresentation(BsonType.String)]
        public TicketTierType TierType { get; set; }

        [BsonElement("price")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }

        [BsonElement("total_seats")]
        public int TotalSeats { get; set; }

        [BsonElement("available_seats")]
        public int AvailableSeats { get; set; }
    }
}
