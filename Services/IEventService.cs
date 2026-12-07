using завдання2.Dtos;
using завдання2.Models;

namespace завдання2.Services
{
    public interface IEventService
    {
        Task<IReadOnlyList<EventResponseDto>> GetAllAsync();
        Task<EventResponseDto> GetByIdAsync(string id);
        Task<EventResponseDto> CreateAsync(CreateEventDto dto);
        Task<EventResponseDto> UpdateAsync(string id, UpdateEventDto dto);
        Task<EventResponseDto> UpdateStatusAsync(string id, EventStatus status);
        Task DeleteAsync(string id);
        Task<EventStatisticsDto> GetStatisticsAsync();
        Task<IReadOnlyList<EventResponseDto>> GetUpcomingEventsAsync(int withinDays);
    }
}
