using AutoMapper;
using MongoDB.Bson;
using завдання2.Dtos;
using завдання2.Exceptions;
using завдання2.Models;
using завдання2.Repositories;

namespace завдання2.Services
{
    public class OrderService : IOrderService
    {
        private const int MaxTicketsPerOrder = 6;
        private const int ReservationMinutes = 15;
        private const decimal StudentDiscountMultiplier = 0.85m;
        private const decimal ServiceFeeRate = 0.05m;

        private readonly IOrderRepository _orders;
        private readonly IEventRepository _events;
        private readonly ITicketTierRepository _tiers;
        private readonly IMapper _mapper;

        public OrderService(
            IOrderRepository orders,
            IEventRepository events,
            ITicketTierRepository tiers,
            IMapper mapper)
        {
            _orders = orders;
            _events = events;
            _tiers = tiers;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<TicketOrderResponseDto>> GetAllAsync()
        {
            var items = await _orders.GetAllAsync();
            return _mapper.Map<IReadOnlyList<TicketOrderResponseDto>>(items);
        }

        public async Task<IReadOnlyList<TicketOrderResponseDto>> GetMyOrdersAsync(string currentUserId)
        {
            var items = await _orders.GetByUserIdAsync(currentUserId);
            return _mapper.Map<IReadOnlyList<TicketOrderResponseDto>>(items);
        }

        public async Task<TicketOrderResponseDto> GetByIdAsync(string id, string currentUserId, bool isAdmin)
        {
            EnsureValidObjectId(id, "замовлення");

            var order = await _orders.GetByIdAsync(id);
            if (order is null)
                throw new NotFoundException($"Замовлення з ID {id} не знайдено.");

            EnsureOrderAccess(order, currentUserId, isAdmin);

            return _mapper.Map<TicketOrderResponseDto>(order);
        }

        public async Task<TicketOrderResponseDto> ReserveTicketsAsync(
            ReserveOrderRequest request,
            string currentUserId,
            string currentUserDisplay)
        {
            if (request.Quantity <= 0 || request.Quantity > MaxTicketsPerOrder)
                throw new BadRequestException($"Один користувач може забронювати від 1 до {MaxTicketsPerOrder} квитків в межах одного замовлення.");

            EnsureValidObjectId(request.EventId, "події");
            EnsureValidObjectId(request.TicketTierId, "категорії квитків");

            // 1. Завантаження сутностей через репозиторії
            var ev = await _events.GetByIdAsync(request.EventId);
            if (ev is null)
                throw new NotFoundException($"Подію з ID {request.EventId} не знайдено.");

            // 2. Перевірка статусу події та часових меж
            if (ev.EventStatus != EventStatus.Published)
                throw new ConflictException($"Бронювання неможливе: подія має статус '{ev.EventStatus}'. Очікується 'Published'.");

            if (ev.EventDate <= DateTime.UtcNow)
                throw new ConflictException("Бронювання неможливе: дата проведення заходу вже минула.");

            var tier = await _tiers.GetByIdAsync(request.TicketTierId);
            if (tier is null)
                throw new NotFoundException($"Категорію квитків з ID {request.TicketTierId} не знайдено.");

            if (!string.Equals(tier.EventId, ev.ID, StringComparison.OrdinalIgnoreCase))
                throw new ConflictException($"Категорія квитків '{tier.Name}' не належить події з ID {ev.ID}.");

            if (tier.AvailableSeats < request.Quantity)
                throw new ConflictException($"Недостатньо вільних місць у секторі '{tier.Name}'. Залишок: {tier.AvailableSeats}, запитано: {request.Quantity}.");

            // 3. Атомарне блокування місць у секторі
            if (!await _tiers.TryReserveSeatsAsync(tier.ID, request.Quantity))
                throw new ConflictException($"Місця в секторі '{tier.Name}' щойно розібрали.");

            // 4. Формування та збереження замовлення у статусі Pending на 15 хвилин
            var now = DateTime.UtcNow;
            var order = _mapper.Map<TicketOrder>(request);
            order.UserId = currentUserId;
            order.User = string.IsNullOrWhiteSpace(request.User) ? currentUserDisplay : request.User.Trim();
            order.EventId = ev.ID;
            order.TicketTierId = tier.ID;
            order.OrderStatus = OrderStatus.Pending;
            order.TicketStatus = TicketStatus.Pending;
            order.ReservedAt = now;
            order.ExpiresAt = now.AddMinutes(ReservationMinutes);

            try
            {
                var created = await _orders.CreateAsync(order);
                return _mapper.Map<TicketOrderResponseDto>(created);
            }
            catch
            {
                await _tiers.ReleaseSeatsAsync(tier.ID, request.Quantity);
                throw;
            }
        }

        public async Task<TicketOrderResponseDto> PayOrderAsync(
            string orderId,
            PayOrderRequest request,
            string currentUserId,
            bool isAdmin)
        {
            EnsureValidObjectId(orderId, "замовлення");

            // 1. Завантаження сутностей
            var order = await _orders.GetByIdAsync(orderId);
            if (order is null)
                throw new NotFoundException($"Замовлення з ID {orderId} не знайдено.");

            EnsureOrderAccess(order, currentUserId, isAdmin);

            // 2. Перевірка статусу та 15-хвилинного вікна резервування
            if (order.OrderStatus != OrderStatus.Pending)
                throw new ConflictException($"Неможливо оплатити замовлення зі статусом '{order.OrderStatus}'. Очікується 'Pending'.");

            var tier = await _tiers.GetByIdAsync(order.TicketTierId);
            if (tier is null)
                throw new NotFoundException("Категорію квитків для замовлення не знайдено.");

            if (DateTime.UtcNow > order.ExpiresAt)
            {
                order.OrderStatus = OrderStatus.Cancelled;
                if (await _orders.ReplaceAsync(order, OrderStatus.Pending))
                {
                    await _tiers.ReleaseSeatsAsync(order.TicketTierId, order.Quantity);
                }

                throw new ConflictException("15-хвилинне вікно резервування вичерпано. Бронь скасовано, місця повернуто у вільний продаж.");
            }

            // 3. Розрахунки: базова вартість, студентська знижка 15% на Standard, сервісний збір 5%
            order.PromoCode = string.IsNullOrWhiteSpace(request.PromoCode) ? null : request.PromoCode.Trim();
            decimal basePrice = tier.Price * order.Quantity;

            bool isStudentPromo = order.PromoCode is not null &&
                                  order.PromoCode.Equals("STUDENT", StringComparison.OrdinalIgnoreCase);

            decimal discountMultiplier = isStudentPromo && tier.TierType == TicketTierType.Standard
                ? StudentDiscountMultiplier
                : 1.0m;

            order.SubtotalPrice = Math.Round(basePrice * discountMultiplier, 2);
            order.ServiceFee = Math.Round(order.SubtotalPrice * ServiceFeeRate, 2);
            order.TotalPrice = order.SubtotalPrice + order.ServiceFee;

            // 4. Оновлення статусів та генерація унікальних захисних кодів квитків
            order.OrderStatus = OrderStatus.Paid;
            order.TicketStatus = TicketStatus.Valid;
            order.PaidAt = DateTime.UtcNow;

            order.TicketCodes.Clear();
            string orderPart = order.ID[^6..];
            for (int i = 1; i <= order.Quantity; i++)
            {
                string uniquePart = Guid.NewGuid().ToString("N")[..8];
                order.TicketCodes.Add($"TICK-{orderPart}-{i}-{uniquePart}".ToUpperInvariant());
            }

            // 5. Збереження зі захистом від подвійної оплати
            if (!await _orders.ReplaceAsync(order, OrderStatus.Pending))
                throw new ConflictException("Замовлення вже було змінено іншим запитом. Оновіть дані та спробуйте ще раз.");

            return _mapper.Map<TicketOrderResponseDto>(order);
        }

        public async Task<TicketOrderResponseDto> RefundOrderAsync(string orderId, string currentUserId, bool isAdmin)
        {
            EnsureValidObjectId(orderId, "замовлення");

            var order = await _orders.GetByIdAsync(orderId);
            if (order is null)
                throw new NotFoundException($"Замовлення з ID {orderId} не знайдено.");

            EnsureOrderAccess(order, currentUserId, isAdmin);

            if (order.OrderStatus != OrderStatus.Paid)
                throw new ConflictException($"Повернення неможливе: замовлення має статус '{order.OrderStatus}'. Очікується 'Paid'.");

            var ev = await _events.GetByIdAsync(order.EventId);
            if (ev is null)
                throw new NotFoundException("Подію для цього замовлення не знайдено.");

            EnsureEventAllowsRefund(ev);

            ApplyRefund(order);

            if (!await _orders.ReplaceAsync(order, OrderStatus.Paid))
                throw new ConflictException("Замовлення вже було змінено іншим запитом. Оновіть дані та спробуйте ще раз.");

            return _mapper.Map<TicketOrderResponseDto>(order);
        }

        public async Task<IReadOnlyList<TicketOrderResponseDto>> RefundOrdersByEventAsync(string eventId)
        {
            EnsureValidObjectId(eventId, "події");

            var ev = await _events.GetByIdAsync(eventId);
            if (ev is null)
                throw new NotFoundException($"Подію з ID {eventId} не знайдено.");

            EnsureEventAllowsRefund(ev);

            var paidOrders = await _orders.GetPaidByEventAsync(ev.ID);
            var refunded = new List<TicketOrder>();

            foreach (var order in paidOrders)
            {
                ApplyRefund(order);

                if (await _orders.ReplaceAsync(order, OrderStatus.Paid))
                {
                    refunded.Add(order);
                }
            }

            return _mapper.Map<IReadOnlyList<TicketOrderResponseDto>>(refunded);
        }

        public async Task DeleteAsync(string id)
        {
            EnsureValidObjectId(id, "замовлення");

            var deleted = await _orders.DeleteAsync(id);
            if (!deleted)
                throw new NotFoundException($"Замовлення з ID {id} не знайдено.");
        }

        private static void EnsureOrderAccess(TicketOrder order, string currentUserId, bool isAdmin)
        {
            if (isAdmin)
                return;

            if (!string.Equals(order.UserId, currentUserId, StringComparison.Ordinal))
                throw new ForbiddenException("У вас немає прав для перегляду або зміни чужого замовлення.");
        }

        private static void EnsureEventAllowsRefund(Event ev)
        {
            if (ev.EventStatus != EventStatus.Cancelled && ev.EventStatus != EventStatus.Postponed)
            {
                throw new ConflictException(
                    $"Повернення неможливе: подія має статус '{ev.EventStatus}'. Дозволено лише для 'Cancelled' або 'Postponed'.");
            }
        }

        private static void ApplyRefund(TicketOrder order)
        {
            // Компенсується 100% номінальної вартості квитків; сервісний збір не повертається
            order.RefundedAmount = order.SubtotalPrice;
            order.TicketStatus = TicketStatus.Refunded;

            for (int i = 0; i < order.TicketCodes.Count; i++)
            {
                if (!order.TicketCodes[i].EndsWith("-DEACTIVATED", StringComparison.Ordinal))
                {
                    order.TicketCodes[i] = $"{order.TicketCodes[i]}-DEACTIVATED";
                }
            }

            order.OrderStatus = OrderStatus.Refunded;
            order.RefundedAt = DateTime.UtcNow;
            order.RefundTransactionId = $"REF-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        }

        private static void EnsureValidObjectId(string id, string entityName)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new BadRequestException($"Некоректний ідентифікатор {entityName} '{id}'. Очікується 24-символьний ObjectId.");
        }
    }
}
