using MongoDB.Bson;
using MongoDB.Driver;
using завдання2.Models;

namespace завдання2.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly IMongoCollection<EventsDocument> _collection;

        public EventRepository(IMongoDatabase db)
        {
            _collection = db.GetCollection<EventsDocument>("events");
        }

        public async Task<IReadOnlyList<Event>> GetAllAsync()
        {
            var documents = await _collection.Find(_ => true).ToListAsync();
            return documents.Select(ToModel).ToList();
        }

        public async Task<Event?> GetByIdAsync(string id)
        {
            // Некоректний ObjectId призвів би до FormatException, тому відсікаємо його заздалегідь
            if (!ObjectId.TryParse(id, out _))
                return null;

            var document = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return document is null ? null : ToModel(document);
        }

        public async Task<Event> CreateAsync(Event ev)
        {
            var document = ToDocument(ev);
            document.Id = string.Empty; // драйвер згенерує новий ObjectId
            await _collection.InsertOneAsync(document);
            return ToModel(document);
        }

        public async Task<Event?> UpdateAsync(string id, Event ev)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var document = ToDocument(ev);
            document.Id = id;

            var result = await _collection.ReplaceOneAsync(x => x.Id == id, document);
            return result.MatchedCount > 0 ? ToModel(document) : null;
        }

        public async Task<Event?> UpdateStatusAsync(string id, EventStatus status)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var update = Builders<EventsDocument>.Update.Set(x => x.EventStatus, status);
            var options = new FindOneAndUpdateOptions<EventsDocument>
            {
                ReturnDocument = ReturnDocument.After
            };

            var document = await _collection.FindOneAndUpdateAsync(x => x.Id == id, update, options);
            return document is null ? null : ToModel(document);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            var result = await _collection.DeleteOneAsync(x => x.Id == id);
            return result.DeletedCount > 0;
        }

        private static Event ToModel(EventsDocument d) => new()
        {
            ID = d.Id,
            Name = d.Name,
            Description = d.Description,
            EventStatus = d.EventStatus,
            EventDate = d.EventDate,
            Venue = d.Venue
        };

        private static EventsDocument ToDocument(Event e) => new()
        {
            Id = e.ID,
            Name = e.Name,
            Description = e.Description,
            EventStatus = e.EventStatus,
            EventDate = e.EventDate.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(e.EventDate, DateTimeKind.Utc)
                : e.EventDate.ToUniversalTime(),
            Venue = e.Venue
        };
    }
}
