using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Branches.Montgomery.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public Customer Customer { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public DateTime OrderPlacedTime { get; set; }
        public DateTime RequestedPickupTime { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public string AllergyNotes { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
