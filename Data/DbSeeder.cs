using MongoDB.Bson;
using MongoDB.Driver;
using завдання2.Models;
using завдання2.Services;

namespace завдання2.Data
{
    public class DbSeeder
    {
        private readonly IMongoCollection<EventsDocument> _events;
        private readonly IMongoCollection<TicketTierDocument> _tiers;
        private readonly IMongoCollection<UserDocument> _users;
        private readonly IPasswordHasher _passwordHasher;

        public DbSeeder(IMongoDatabase db, IPasswordHasher passwordHasher)
        {
            _events = db.GetCollection<EventsDocument>("events");
            _tiers = db.GetCollection<TicketTierDocument>("ticket_tiers");
            _users = db.GetCollection<UserDocument>("users");
            _passwordHasher = passwordHasher;
        }

        public async Task SeedAsync()
        {
            await SeedAdminAsync();

            var count = await _events.CountDocumentsAsync(Builders<EventsDocument>.Filter.Empty);
            if (count > 0)
                return;

            var now = DateTime.UtcNow;

            var events = new List<EventsDocument>
            {
                NewEvent("Рок-фестиваль «Карпатський грім»", "Дводенний open-air фестиваль просто неба.",
                    EventStatus.Published, now.AddDays(30), "Палац спорту, Київ"),
                NewEvent("Джазовий вечір", "Концерт живого джазу в камерній залі.",
                    EventStatus.Published, now.AddDays(14), "Філармонія, Львів"),
                NewEvent("Стендап-тур", "Вечір стендап-комедії від провідних коміків.",
                    EventStatus.Cancelled, now.AddDays(20), "Театр на Подолі, Київ"),
                NewEvent("Фестиваль IT-спільноти", "Конференція, воркшопи та нетворкінг.",
                    EventStatus.Postponed, now.AddDays(60), "Експоцентр, Дніпро")
            };

            await _events.InsertManyAsync(events);

            var tiers = events.SelectMany(e => new[]
            {
                NewTier(e.Id, "Партер", TicketTierType.Standard, 800m, 200),
                NewTier(e.Id, "VIP-ложа", TicketTierType.VIP, 2500m, 50),
                NewTier(e.Id, "Фан-зона", TicketTierType.FanZone, 1500m, 100)
            }).ToList();

            await _tiers.InsertManyAsync(tiers);
        }

        private async Task SeedAdminAsync()
        {
            var adminExists = await _users.CountDocumentsAsync(u => u.Role == UserRole.Admin) > 0;
            if (adminExists)
                return;

            var admin = new UserDocument
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Username = "admin",
                Email = "admin@ticketing.local",
                PasswordHash = _passwordHasher.HashPassword("Admin123!"),
                Role = UserRole.Admin
            };

            await _users.InsertOneAsync(admin);
        }

        private static EventsDocument NewEvent(string name, string description, EventStatus status, DateTime date, string venue) => new()
        {
            Id = ObjectId.GenerateNewId().ToString(),
            Name = name,
            Description = description,
            EventStatus = status,
            EventDate = date,
            Venue = venue
        };

        private static TicketTierDocument NewTier(string eventId, string name, TicketTierType type, decimal price, int seats) => new()
        {
            Id = ObjectId.GenerateNewId().ToString(),
            EventId = eventId,
            Name = name,
            TierType = type,
            Price = price,
            TotalSeats = seats,
            AvailableSeats = seats
        };
    }
}
