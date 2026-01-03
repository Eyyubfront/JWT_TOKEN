using AutoMapper;
using ConfigarutionPorject.Entities;
using ConfigarutionPorject.Entities.DTOs.OrderDto;

namespace ConfigarutionPorject.Profiles
{
    public class OrderItemProfile:Profile
    {
        public OrderItemProfile()
        {
            CreateMap<OrderItem, GetOrderItemDto>();
            CreateMap<CreateOrderItemDto, OrderItem>();
            CreateMap<UpdateOrderItemDto, OrderItem>();
        }
    }
}
