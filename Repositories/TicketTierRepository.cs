using MongoDB.Bson;
using MongoDB.Driver;
using завдання2.Models;

namespace завдання2.Repositories
{
    public class TicketTierRepository : ITicketTierRepository
    {
        private readonly IMongoCollection<TicketTierDocument> _collection;

        public TicketTierRepository(IMongoDatabase db)
        {
            _collection = db.GetCollection<TicketTierDocument>("ticket_tiers");
        }

        public async Task<IReadOnlyList<TicketTier>> GetAllAsync()
        {
            var documents = await _collection.Find(_ => true).ToListAsync();
            return documents.Select(ToModel).ToList();
        }

        public async Task<IReadOnlyList<TicketTier>> GetByEventIdAsync(string eventId)
        {
            if (!ObjectId.TryParse(eventId, out _))
                return new List<TicketTier>();

            var documents = await _collection.Find(x => x.EventId == eventId).ToListAsync();
            return documents.Select(ToModel).ToList();
        }

        public async Task<TicketTier?> GetByIdAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var document = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return document is null ? null : ToModel(document);
        }

        public async Task<TicketTier> CreateAsync(TicketTier tier)
        {
            var document = ToDocument(tier);
            document.Id = string.Empty;
            await _collection.InsertOneAsync(document);
            return ToModel(document);
        }

        public async Task<TicketTier?> UpdateAsync(string id, TicketTier tier)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var document = ToDocument(tier);
            document.Id = id;

            var result = await _collection.ReplaceOneAsync(x => x.Id == id, document);
            return result.MatchedCount > 0 ? ToModel(document) : null;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            var result = await _collection.DeleteOneAsync(x => x.Id == id);
            return result.DeletedCount > 0;
        }

        public async Task<bool> TryReserveSeatsAsync(string id, int quantity)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            // Фільтр і зменшення виконуються однією атомарною операцією,
            // тому два одночасні запити не можуть "продати" одні й ті самі місця двічі.
            var update = Builders<TicketTierDocument>.Update.Inc(x => x.AvailableSeats, -quantity);
            var result = await _collection.UpdateOneAsync(
                x => x.Id == id && x.AvailableSeats >= quantity,
                update);

            return result.ModifiedCount > 0;
        }

        public async Task ReleaseSeatsAsync(string id, int quantity)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            var update = Builders<TicketTierDocument>.Update.Inc(x => x.AvailableSeats, quantity);
            await _collection.UpdateOneAsync(x => x.Id == id, update);
        }

        private static TicketTier ToModel(TicketTierDocument d) => new()
        {
            ID = d.Id,
            EventId = d.EventId,
            Name = d.Name,
            TierType = d.TierType,
            Price = d.Price,
            TotalSeats = d.TotalSeats,
            AvailableSeats = d.AvailableSeats
        };

        private static TicketTierDocument ToDocument(TicketTier t) => new()
        {
            Id = t.ID,
            EventId = t.EventId,
            Name = t.Name,
            TierType = t.TierType,
            Price = t.Price,
            TotalSeats = t.TotalSeats,
            AvailableSeats = t.AvailableSeats
        };
    }
}
