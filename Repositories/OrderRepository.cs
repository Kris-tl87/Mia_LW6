using MongoDB.Bson;
using MongoDB.Driver;
using завдання2.Models;

namespace завдання2.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IMongoCollection<TicketOrderDocument> _collection;

        public OrderRepository(IMongoDatabase db)
        {
            _collection = db.GetCollection<TicketOrderDocument>("orders");
        }

        public async Task<IReadOnlyList<TicketOrder>> GetAllAsync()
        {
            var documents = await _collection.Find(_ => true).ToListAsync();
            return documents.Select(ToModel).ToList();
        }

        public async Task<IReadOnlyList<TicketOrder>> GetByUserIdAsync(string userId)
        {
            var documents = await _collection.Find(x => x.UserId == userId).ToListAsync();
            return documents.Select(ToModel).ToList();
        }

        public async Task<TicketOrder?> GetByIdAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var document = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return document is null ? null : ToModel(document);
        }

        public async Task<IReadOnlyList<TicketOrder>> GetPaidByEventAsync(string eventId)
        {
            if (!ObjectId.TryParse(eventId, out _))
                return new List<TicketOrder>();

            var documents = await _collection
                .Find(x => x.EventId == eventId && x.OrderStatus == OrderStatus.Paid)
                .ToListAsync();

            return documents.Select(ToModel).ToList();
        }

        public async Task<TicketOrder> CreateAsync(TicketOrder order)
        {
            var document = ToDocument(order);

            // Порожній Id → драйвер сам згенерує ObjectId і запише його в document.Id
            await _collection.InsertOneAsync(document);
            return ToModel(document);
        }

        public async Task<bool> UpdateAsync(string id, TicketOrder order)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            var document = ToDocument(order);
            document.Id = id;
            var result = await _collection.ReplaceOneAsync(x => x.Id == id, document);
            return result.MatchedCount > 0;
        }

        public async Task<bool> ReplaceAsync(TicketOrder order, OrderStatus expectedStatus)
        {
            var id = order.ID;
            if (!ObjectId.TryParse(id, out _))
                return false;

            var document = ToDocument(order);
            var result = await _collection.ReplaceOneAsync(
                x => x.Id == id && x.OrderStatus == expectedStatus,
                document);

            return result.MatchedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            var result = await _collection.DeleteOneAsync(x => x.Id == id);
            return result.DeletedCount > 0;
        }

        private static TicketOrder ToModel(TicketOrderDocument d) => new()
        {
            ID = d.Id,
            UserId = d.UserId,
            User = d.User,
            EventId = d.EventId,
            TicketTierId = d.TicketTierId,
            Quantity = d.Quantity,
            OrderStatus = d.OrderStatus,
            TicketStatus = d.TicketStatus,
            ReservedAt = d.ReservedAt,
            ExpiresAt = d.ExpiresAt,
            PaidAt = d.PaidAt,
            RefundedAt = d.RefundedAt,
            PromoCode = d.PromoCode,
            SubtotalPrice = d.SubtotalPrice,
            ServiceFee = d.ServiceFee,
            TotalPrice = d.TotalPrice,
            RefundedAmount = d.RefundedAmount,
            RefundTransactionId = d.RefundTransactionId,
            TicketCodes = d.TicketCodes ?? new List<string>()
        };

        private static TicketOrderDocument ToDocument(TicketOrder o) => new()
        {
            Id = o.ID,
            UserId = o.UserId,
            User = o.User,
            EventId = o.EventId,
            TicketTierId = o.TicketTierId,
            Quantity = o.Quantity,
            OrderStatus = o.OrderStatus,
            TicketStatus = o.TicketStatus,
            ReservedAt = o.ReservedAt,
            ExpiresAt = o.ExpiresAt,
            PaidAt = o.PaidAt,
            RefundedAt = o.RefundedAt,
            PromoCode = o.PromoCode,
            SubtotalPrice = o.SubtotalPrice,
            ServiceFee = o.ServiceFee,
            TotalPrice = o.TotalPrice,
            RefundedAmount = o.RefundedAmount,
            RefundTransactionId = o.RefundTransactionId,
            TicketCodes = o.TicketCodes ?? new List<string>()
        };
    }
}
