using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Models
{
    public class OrderLine
    {
        public Product Item { get; set; }

        public int Quantity { get; set; }

        public decimal LineTotal
        {
            get
            {
                return Item.Price * Quantity;
            }
        }
    }
}
