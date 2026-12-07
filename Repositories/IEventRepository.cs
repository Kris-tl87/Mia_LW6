using завдання2.Models;

namespace завдання2.Repositories
{
    public interface IEventRepository
    {
        Task<IReadOnlyList<Event>> GetAllAsync();
        Task<Event?> GetByIdAsync(string id);
        Task<Event> CreateAsync(Event ev);
        Task<Event?> UpdateAsync(string id, Event ev);
        Task<Event?> UpdateStatusAsync(string id, EventStatus status);
        Task<bool> DeleteAsync(string id);
    }
}
