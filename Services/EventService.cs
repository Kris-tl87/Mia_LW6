using AutoMapper;
using MongoDB.Bson;
using завдання2.Dtos;
using завдання2.Exceptions;
using завдання2.Models;
using завдання2.Repositories;

namespace завдання2.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _events;
        private readonly IMapper _mapper;

        public EventService(IEventRepository events, IMapper mapper)
        {
            _events = events;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<EventResponseDto>> GetAllAsync()
        {
            var items = await _events.GetAllAsync();
            return _mapper.Map<IReadOnlyList<EventResponseDto>>(items);
        }

        public async Task<EventResponseDto> GetByIdAsync(string id)
        {
            EnsureValidObjectId(id, "події");

            var ev = await _events.GetByIdAsync(id);
            if (ev is null)
                throw new NotFoundException($"Подію з ID {id} не знайдено.");

            return _mapper.Map<EventResponseDto>(ev);
        }

        public async Task<EventResponseDto> CreateAsync(CreateEventDto dto)
        {
            if (dto.EventDate <= DateTime.UtcNow)
                throw new BadRequestException("Дата події повинна бути в майбутньому.");

            var ev = _mapper.Map<Event>(dto);
            var created = await _events.CreateAsync(ev);
            return _mapper.Map<EventResponseDto>(created);
        }

        public async Task<EventResponseDto> UpdateAsync(string id, UpdateEventDto dto)
        {
            EnsureValidObjectId(id, "події");

            if (dto.EventDate <= DateTime.UtcNow)
                throw new BadRequestException("Дата події повинна бути в майбутньому.");

            var ev = _mapper.Map<Event>(dto);
            var updated = await _events.UpdateAsync(id, ev);
            if (updated is null)
                throw new NotFoundException($"Подію з ID {id} не знайдено.");

            return _mapper.Map<EventResponseDto>(updated);
        }

        public async Task<EventResponseDto> UpdateStatusAsync(string id, EventStatus status)
        {
            EnsureValidObjectId(id, "події");

            if (!Enum.IsDefined(typeof(EventStatus), status))
                throw new BadRequestException("Некоректне значення статусу події.");

            var updated = await _events.UpdateStatusAsync(id, status);
            if (updated is null)
                throw new NotFoundException($"Подію з ID {id} не знайдено.");

            return _mapper.Map<EventResponseDto>(updated);
        }

        public async Task DeleteAsync(string id)
        {
            EnsureValidObjectId(id, "події");

            var deleted = await _events.DeleteAsync(id);
            if (!deleted)
                throw new NotFoundException($"Подію з ID {id} не знайдено.");
        }

        public async Task<EventStatisticsDto> GetStatisticsAsync()
        {
            var items = await _events.GetAllAsync();
            var now = DateTime.UtcNow;

            var upcomingPublishedDates = items
                .Where(e => e.EventStatus == EventStatus.Published && e.EventDate > now)
                .Select(e => e.EventDate)
                .OrderBy(d => d)
                .ToList();

            return new EventStatisticsDto
            {
                TotalEvents = items.Count,
                PublishedCount = items.Count(e => e.EventStatus == EventStatus.Published),
                CancelledCount = items.Count(e => e.EventStatus == EventStatus.Cancelled),
                PostponedCount = items.Count(e => e.EventStatus == EventStatus.Postponed),
                CompletedCount = items.Count(e => e.EventStatus == EventStatus.Completed),
                UpcomingPublishedCount = upcomingPublishedDates.Count,
                NextUpcomingEventDate = upcomingPublishedDates.FirstOrDefault() == default
                    ? null
                    : upcomingPublishedDates.First()
            };
        }

        public async Task<IReadOnlyList<EventResponseDto>> GetUpcomingEventsAsync(int withinDays)
        {
            if (withinDays <= 0)
                throw new BadRequestException("Кількість днів повинна бути більшою за 0.");

            var items = await _events.GetAllAsync();
            var now = DateTime.UtcNow;
            var upperBound = now.AddDays(withinDays);

            var upcoming = items
                .Where(e => e.EventStatus == EventStatus.Published
                    && e.EventDate > now
                    && e.EventDate <= upperBound)
                .OrderBy(e => e.EventDate)
                .ToList();

            return _mapper.Map<IReadOnlyList<EventResponseDto>>(upcoming);
        }

        private static void EnsureValidObjectId(string id, string entityName)
        {
            if (!ObjectId.TryParse(id, out _))
                throw new BadRequestException($"Некоректний ідентифікатор {entityName} '{id}'. Очікується 24-символьний ObjectId.");
        }
    }
}
