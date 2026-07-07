using AutoMapper;
using SalesOrderAPI.Application.DTOs;
using SalesOrderAPI.Domain.Entities;

namespace SalesOrderAPI.Application.Mapping;

public sealed class SalesOrderProfile : Profile
{
    public SalesOrderProfile()
    {
        CreateMap<Client, ClientDto>();
        CreateMap<Client, ClientLookupDto>();
        CreateMap<CreateClientDto, Client>()
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.CustomerName.Trim()))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address.Trim()))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City.Trim()))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone.Trim()))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Trim()));
        CreateMap<Item, ItemDto>();
        CreateMap<Item, ItemLookupDto>();
        CreateMap<CreateItemDto, Item>()
            .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.ItemCode.Trim()))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description.Trim()));
        CreateMap<OrderDetail, OrderDetailDto>()
            .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : string.Empty))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Item != null ? src.Item.Description : string.Empty));
        CreateMap<Order, OrderListDto>()
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Client != null ? src.Client.CustomerName : string.Empty));
        CreateMap<Order, OrderResponseDto>()
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Client != null ? src.Client.CustomerName : string.Empty))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Client != null ? src.Client.Address : string.Empty))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Client != null ? src.Client.City : string.Empty))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Client != null ? src.Client.Phone : string.Empty));
    }
}
