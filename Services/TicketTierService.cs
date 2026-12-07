using AutoMapper;
using MongoDB.Bson;
using завдання2.Dtos;
using завдання2.Exceptions;
using завдання2.Models;
using завдання2.Repositories;

namespace завдання2.Services
{
    public class TicketTierService : ITicketTierService
    {
        private readonly ITicketTierRepository _tiers;
        private readonly IEventRepository _events;
        private readonly IMapper _mapper;

        public TicketTierService(ITicketTierRepository tiers, IEventRepository events, IMapper mapper)
        {
            _tiers = tiers;
            _events = events;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<TicketTierResponseDto>> GetAllAsync()
        {
            var items = await _tiers.GetAllAsync();
            return _mapper.Map<IReadOnlyList<TicketTierResponseDto>>(items);
        }

        public async Task<IReadOnlyList<TicketTierResponseDto>> GetByEventIdAsync(string eventId)
        {
            EnsureValidObjectId(eventId, "події");

            var ev = await _events.GetByIdAsync(eventId);
            if (ev is null)
                throw new NotFoundException($"Подію з ID {eventId} не знайдено.");

            var items = await _tiers.GetByEventIdAsync(ev.ID);
            return _mapper.Map<IReadOnlyList<TicketTierResponseDto>>(items);
        }

        public async Task<TicketTierResponseDto> GetByIdAsync(string id)
        {
            EnsureValidObjectId(id, "категорії квитків");

            var tier = await _tiers.GetByIdAsync(id);
            if (tier is null)
                throw new NotFoundException($"Категорію квитків з ID {id} не знайдено.");

            return _mapper.Map<TicketTierResponseDto>(tier);
        }

        public async Task<TicketTierResponseDto> CreateAsync(CreateTicketTierDto dto)
        {
            var tier = _mapper.Map<TicketTier>(dto);
            ValidateTierInput(tier);

            var ev = await _events.GetByIdAsync(tier.EventId);
            if (ev is null)
                throw new NotFoundException($"Подію з ID {tier.EventId} не знайдено.");

            var created = await _tiers.CreateAsync(tier);
            return _mapper.Map<TicketTierResponseDto>(created);
        }

        public async Task<TicketTierResponseDto> UpdateAsync(string id, UpdateTicketTierDto dto)
        {
            EnsureValidObjectId(id, "категорії квитків");

            var tier = _mapper.Map<TicketTier>(dto);
            ValidateTierInput(tier);

            var ev = await _events.GetByIdAsync(tier.EventId);
            if (ev is null)
                throw new NotFoundException($"Подію з ID {tier.EventId} не знайдено.");

            var updated = await _tiers.UpdateAsync(id, tier);
            if (updated is null)
                throw new NotFoundException($"Категорію квитків з ID {id} не знайдено.");

            return _mapper.Map<TicketTierResponseDto>(updated);
        }

        public async Task DeleteAsync(string id)
        {
            EnsureValidObjectId(id, "категорії квитків");

            var deleted = await _tiers.DeleteAsync(id);
            if (!deleted)
                throw new NotFoundException($"Категорію квитків з ID {id} не знайдено.");
        }

        private static void ValidateTierInput(TicketTier tier)
        {
            EnsureValidObjectId(tier.EventId, "події");

            if (string.IsNullOrWhiteSpace(tier.Name))
                throw new BadRequestException("Назва категорії квитків є обов'язковою.");

            if (!Enum.IsDefined(typeof(TicketTierType), tier.TierType))
                throw new BadRequestException("Некоректний тип категорії квитків.");

            if (tier.Price < 0)
                throw new BadRequestException("Ціна квитка не може бути від'ємною.");

            if (tier.TotalSeats <= 0)
                throw new BadRequestException("Загальна кількість місць повинна бути більшою за 0.");

            if (tier.AvailableSeats < 0 || tier.AvailableSeats > tier.TotalSeats)
                throw new BadRequestException("Кількість доступних місць повинна бути від 0 до загальної кількості місць.");
        }

        private static void EnsureValidObjectId(string id, string entityName)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new BadRequestException($"Некоректний ідентифікатор {entityName} '{id}'. Очікується 24-символьний ObjectId.");
        }
    }
}
