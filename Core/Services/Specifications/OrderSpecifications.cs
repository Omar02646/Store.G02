using Domain.Models.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class OrderSpecifications :BaseSpecifications<Order,Guid> 
    {

        public OrderSpecifications(Guid id):base(O=>O.Id==id)
        {
            AddIncludeExpression(O => O.DeliveryMethod);
            AddIncludeExpression(O => O.orderItems);
        }
        public OrderSpecifications(string userEmail ):base(O=>O.UserEmail==userEmail)
        {
            AddIncludeExpression(O => O.DeliveryMethod);
            AddIncludeExpression(O => O.orderItems);
            AddOrderByExpression(O => O.OrderDate);
        }
    }
}
