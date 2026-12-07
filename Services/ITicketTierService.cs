using завдання2.Dtos;

namespace завдання2.Services
{
    public interface ITicketTierService
    {
        Task<IReadOnlyList<TicketTierResponseDto>> GetAllAsync();
        Task<IReadOnlyList<TicketTierResponseDto>> GetByEventIdAsync(string eventId);
        Task<TicketTierResponseDto> GetByIdAsync(string id);
        Task<TicketTierResponseDto> CreateAsync(CreateTicketTierDto dto);
        Task<TicketTierResponseDto> UpdateAsync(string id, UpdateTicketTierDto dto);
        Task DeleteAsync(string id);
    }
}
