using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Branches.Montgomery.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public BakeryItem Item { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string CustomInstructions { get; set; }
        public decimal Subtotal => Quantity * UnitPrice;
    }
}
