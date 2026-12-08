using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Services
{
    public class PricingService
    {
        public static decimal GetDiscount(decimal subtotal)
        {
            if (subtotal is >= 50m and <= 99.99m)
            {
                return subtotal * 0.05m; // 5% discount for orders over $50
            }
            else if (subtotal >= 100m)
            {
                return subtotal * 0.12m; // 12% discount for orders over $100
            }
            else
            {
                return 0.00m;
            }
        }
    }
}
