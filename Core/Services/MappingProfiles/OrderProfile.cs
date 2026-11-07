using AutoMapper;
using Domain.Models.Order;
using Shared.OrderModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class OrderProfile:Profile
    {

        public OrderProfile()
        {

            CreateMap<Address, AddressDto>().ReverseMap();

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductId, o => o.MapFrom(s => s.productInOrderItem.ProductId))
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.productInOrderItem.ProductName))
                .ForMember(d => d.PictureUrl, o => o.MapFrom(s => s.productInOrderItem.PictureUrl))
                ;

            CreateMap<Order, OrderResultDto>()
                .ForMember(d => d.PaymentStatus, o => o.MapFrom(s => s.PaymentStatus.ToString()))
                .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName))
                .ForMember(d => d.Total, o => o.MapFrom(s => s.DeliveryMethod.Cost + s.SubTotal));



            CreateMap<DeliveryMethod, DeliveryMethodDto>();
        }


    }
}

