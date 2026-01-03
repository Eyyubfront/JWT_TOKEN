using AutoMapper;
using ConfigarutionPorject.Entities;
using ConfigarutionPorject.Entities.DTOs.CagtegoryDtos;
using ConfigarutionPorject.Entities.DTOs.OrderDto;
namespace ConfigarutionPorject.Profiles
{
    public class OrderProfile: Profile
    {
       
        public OrderProfile()
        {
            CreateMap<Order, GetOrderDto>();
            CreateMap<CreateOrderDto, Order>();
            CreateMap<UpdateOrderDto, Order>();

        }

    }


}
