using AutoMapper;
using Gamestore.Application.Features.Orders.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Orders;

public sealed class OrdersProfile : Profile
{
    public OrdersProfile()
    {
        CreateMap<Order, OrderResponse>();
    }
}