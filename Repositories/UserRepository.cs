using MongoDB.Bson;
using MongoDB.Driver;
using завдання2.Models;

namespace завдання2.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<UserDocument> _collection;

        public UserRepository(IMongoDatabase db)
        {
            _collection = db.GetCollection<UserDocument>("users");
        }

        public async Task<IReadOnlyList<User>> GetAllAsync()
        {
            var documents = await _collection.Find(_ => true).ToListAsync();
            return documents.Select(ToModel).ToList();
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var document = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return document is null ? null : ToModel(document);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var normalized = email.Trim().ToLowerInvariant();
            var document = await _collection.Find(x => x.Email == normalized).FirstOrDefaultAsync();
            return document is null ? null : ToModel(document);
        }

        public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            var document = await _collection.Find(x => x.RefreshToken == refreshToken).FirstOrDefaultAsync();
            return document is null ? null : ToModel(document);
        }

        public async Task<User> CreateAsync(User user)
        {
            var document = ToDocument(user);
            document.Id = string.Empty;
            document.Email = document.Email.Trim().ToLowerInvariant();
            await _collection.InsertOneAsync(document);
            return ToModel(document);
        }

        public async Task<bool> UpdateAsync(User user)
        {
            if (!ObjectId.TryParse(user.ID, out _))
                return false;

            var document = ToDocument(user);
            document.Email = document.Email.Trim().ToLowerInvariant();
            var result = await _collection.ReplaceOneAsync(x => x.Id == user.ID, document);
            return result.MatchedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            var result = await _collection.DeleteOneAsync(x => x.Id == id);
            return result.DeletedCount > 0;
        }

        private static User ToModel(UserDocument d) => new()
        {
            ID = d.Id,
            Username = d.Username,
            Email = d.Email,
            PasswordHash = d.PasswordHash,
            Role = d.Role,
            RefreshToken = d.RefreshToken,
            RefreshTokenExpiryTime = d.RefreshTokenExpiryTime
        };

        private static UserDocument ToDocument(User u) => new()
        {
            Id = u.ID,
            Username = u.Username,
            Email = u.Email,
            PasswordHash = u.PasswordHash,
            Role = u.Role,
            RefreshToken = u.RefreshToken,
            RefreshTokenExpiryTime = u.RefreshTokenExpiryTime
        };
    }
}
