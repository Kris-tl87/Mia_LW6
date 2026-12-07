using завдання2.Models;

namespace завдання2.Repositories
{
    public interface IOrderRepository
    {
        Task<IReadOnlyList<TicketOrder>> GetAllAsync();
        Task<IReadOnlyList<TicketOrder>> GetByUserIdAsync(string userId);
        Task<TicketOrder?> GetByIdAsync(string id);
        Task<IReadOnlyList<TicketOrder>> GetPaidByEventAsync(string eventId);
        Task<TicketOrder> CreateAsync(TicketOrder order);
        Task<bool> UpdateAsync(string id, TicketOrder order);

        // Повністю замінює замовлення, але лише якщо в БД воно все ще має статус expectedStatus.
        // false — замовлення вже змінив інший запит (або його немає).
        Task<bool> ReplaceAsync(TicketOrder order, OrderStatus expectedStatus);
        Task<bool> DeleteAsync(string id);
    }
}
