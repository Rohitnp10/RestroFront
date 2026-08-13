using AutoMapper;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        // Maps incoming DTO onto the existing tracked entity.
        // Ignore fields that shouldn't be overwritten from client input.
        CreateMap<OrdersDto, OrdersDto>()
          .ForMember(dest => dest.OrdersId, opt => opt.Ignore());
    }
}