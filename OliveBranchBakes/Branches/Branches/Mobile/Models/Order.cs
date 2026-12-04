using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Models
{
    public class Order
    {
        public string ConfirmationNumber { get; set; }

        public Customer Customer { get; set; }

        public List<OrderLine> Lines { get; set; }

        public decimal Subtotal { get; }
        public decimal Discount { get; }
        public decimal Fees { get; }
        public decimal Tax { get; }
        public decimal Total { get; }

        public PickupTime PickupTime { get; set; }
        public enum OrderStatus
        {
            Pending,
            Confirmed,
            Cancelled,
            Completed
        }
        public OrderStatus Status { get; set; }
    }
}
