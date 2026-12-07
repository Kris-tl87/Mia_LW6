using AutoMapper;
using завдання2.Dtos;
using завдання2.Models;

namespace завдання2.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Event
            CreateMap<CreateEventDto, Event>();
            CreateMap<UpdateEventDto, Event>();
            CreateMap<Event, EventResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));

            // TicketTier
            CreateMap<CreateTicketTierDto, TicketTier>()
                .ForMember(dest => dest.AvailableSeats, opt => opt.MapFrom(src => src.TotalSeats));
            CreateMap<UpdateTicketTierDto, TicketTier>();
            CreateMap<TicketTier, TicketTierResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));

            // TicketOrder
            CreateMap<ReserveOrderRequest, TicketOrder>()
                .ForMember(dest => dest.User, opt => opt.MapFrom(src => (src.User ?? string.Empty).Trim()));
            CreateMap<TicketOrder, TicketOrderResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));

            // User
            CreateMap<RegisterRequestDto, User>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username.Trim()))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Trim().ToLowerInvariant()))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(_ => UserRole.User));
            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));
        }
    }
}
