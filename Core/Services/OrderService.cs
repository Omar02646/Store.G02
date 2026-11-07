using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models;
using Domain.Models.Order;
using Services.Abstractions;
using Services.Specifications;
using Shared.OrderModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class OrderService(IMapper mapper,
        IBasketRepository basketRepository
        ,IUnitOfWork unitOfWork) : IOrderService
    {
        public async Task<OrderResultDto> CreateOrderAsync(OrderRequestDto orderRequest, string userEmail)
        {
            //1.Address
           var Address= mapper.Map<Address>(orderRequest.ShipToAddress);

            //2.Order Items
           var basket=await basketRepository.GetBasketAsync(orderRequest.BasketId);
            if (basket is null) throw new BasketNotFound(orderRequest.BasketId);

            var orderItems = new List<OrderItem>();
            foreach (var item in basket.Items) 
            {
                var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);
                if (product is null) throw new ProductNotFoundException(item.Id);
                var orderItem=new OrderItem(new ProductInOrderItem(product.Id,product.Name,product.PictureUrl),item.Quantity,product.Price);
               orderItems.Add(orderItem);

            }
            //3. Get Delivery Method
           var DeliveryMethod= await unitOfWork.GetRepository<DeliveryMethod,int>().GetByIdAsync(orderRequest.DeliveryMethodId);
            if (DeliveryMethod is null) throw new DeliveryNotFoundException(orderRequest.DeliveryMethodId);

            var subTotal = orderItems.Sum(i => i.Price * i.Quantity);

            //5. TODO ::Create Payment Intent Id ---


            //Create Order
            var order = new Order(userEmail,Address,orderItems,DeliveryMethod,subTotal,"");

           await unitOfWork.GetRepository<Order, Guid>().AddAsync(order);
           var count=  await unitOfWork.SaveChangesAync();
            if (count == 0) throw new OrderCreateBadRequestException();
           var orderDto= mapper.Map<OrderResultDto>(order);

            return orderDto;
        }

        public async Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethods()
        {
          var DeliveryMethod= await unitOfWork.GetRepository<DeliveryMethod,int>().GetAllAsync();

           var deliveryDto= mapper.Map<IEnumerable<DeliveryMethodDto>>(DeliveryMethod);

            return deliveryDto;
        }

        public async Task<OrderResultDto> GetOrderByIdAsync(Guid id)
        {
          var spec = new OrderSpecifications(id);

          var order= await unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(spec);
            if (order is null) throw new OrderNotFoundException(id);
          var result=  mapper.Map<OrderResultDto>(order);
          return result;
        }

        public async Task<IEnumerable<OrderResultDto>> GetOrdersByUserEmailAsync(string UserEmail)
        {
            var spec = new OrderSpecifications(UserEmail);

            var orders = await unitOfWork.GetRepository<Order, Guid>().GetAllAsync(spec);
   
            var result = mapper.Map<IEnumerable<OrderResultDto>>(orders);
            return result;
        }
    }
}
  