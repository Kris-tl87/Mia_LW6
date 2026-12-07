using завдання2.Models;

namespace завдання2.Repositories
{
    public interface ITicketTierRepository
    {
        Task<IReadOnlyList<TicketTier>> GetAllAsync();
        Task<IReadOnlyList<TicketTier>> GetByEventIdAsync(string eventId);
        Task<TicketTier?> GetByIdAsync(string id);
        Task<TicketTier> CreateAsync(TicketTier tier);
        Task<TicketTier?> UpdateAsync(string id, TicketTier tier);
        Task<bool> DeleteAsync(string id);

        // Атомарно зменшує AvailableSeats, лише якщо місць достатньо. false — місць не вистачило.
        Task<bool> TryReserveSeatsAsync(string id, int quantity);

        // Повертає місця у вільний продаж.
        Task ReleaseSeatsAsync(string id, int quantity);
    }
}
