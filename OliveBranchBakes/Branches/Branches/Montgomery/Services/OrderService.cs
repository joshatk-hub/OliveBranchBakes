using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OliveBranchBakes.Branches.Montgomery.Models;

namespace OliveBranchBakes.Branches.Montgomery.Properties
{
    public class OrderService
    {
        public List<Order> GetAllOrders() => new List<Order>();
        public bool SubmitOrder(Order order) => true;
        public void UpdateOrderStatus(int orderId, OrderStatus status) { }
    }
}
