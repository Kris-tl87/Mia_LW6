using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace завдання2.Models
{
    public class EventsDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        [BsonElement("event_status")]
        [BsonRepresentation(BsonType.String)]
        public EventStatus EventStatus { get; set; }

        [BsonElement("event_date")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime EventDate { get; set; }

        [BsonElement("venue")]
        public string Venue { get; set; } = string.Empty;
    }
}
