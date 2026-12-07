using завдання2.Dtos;

namespace завдання2.Services
{
    public interface IOrderService
    {
        Task<IReadOnlyList<TicketOrderResponseDto>> GetAllAsync();
        Task<IReadOnlyList<TicketOrderResponseDto>> GetMyOrdersAsync(string currentUserId);
        Task<TicketOrderResponseDto> GetByIdAsync(string id, string currentUserId, bool isAdmin);

        // Бізнес-задача 1: Бронювання та тимчасове холдування квитків на 15 хвилин
        Task<TicketOrderResponseDto> ReserveTicketsAsync(ReserveOrderRequest request, string currentUserId, string currentUserDisplay);

        // Бізнес-задача 2: Оплата, розрахунок знижки/збору та генерація квитків
        Task<TicketOrderResponseDto> PayOrderAsync(string orderId, PayOrderRequest request, string currentUserId, bool isAdmin);

        // Бізнес-задача 3: Індивідуальне та масове повернення квитків
        Task<TicketOrderResponseDto> RefundOrderAsync(string orderId, string currentUserId, bool isAdmin);
        Task<IReadOnlyList<TicketOrderResponseDto>> RefundOrdersByEventAsync(string eventId);

        Task DeleteAsync(string id);
    }
}
