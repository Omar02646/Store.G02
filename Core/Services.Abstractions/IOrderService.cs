using Domain.Models.Order;
using Shared.OrderModels;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IOrderService
    {
        //Get Order By Id Async

      Task<OrderResultDto>  GetOrderByIdAsync(Guid id);

        //Get Order By User Email Async
        Task<IEnumerable<OrderResultDto>>  GetOrdersByUserEmailAsync(string UserEmail);

        //Create Order


       Task<OrderResultDto> CreateOrderAsync(OrderRequestDto orderRequest, string userEmail);


        //Get All Delivery Methods

       Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethods();



    }
}
