using OliveBranchBakes.Branches.Mobile.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace OliveBranchBakes.Branches.Mobile.Services
{
    public class SchedulingService
    {
        public static TimeSpan openingTime = new TimeSpan(8, 0, 0); // 8:00 AM
        public static bool ValidatePickupTime(PickupTime selectedPickupTime)
        {
            // Check if the selected pickup time is in the past
            if (selectedPickupTime.PickupDateTime < DateTime.Now)
            {
                return false;
            }
            TimeSpan closingTime = selectedPickupTime.PickupDateTime.DayOfWeek == DayOfWeek.Sunday
                ? new TimeSpan(13, 0, 0)
                : new TimeSpan(17, 30, 0);

            TimeSpan pickupTime = selectedPickupTime.PickupDateTime.TimeOfDay;

            // Check operating hours
            if (pickupTime < openingTime || pickupTime >= closingTime)
                return false;

            // Ensure pickup time is on a 30-minute interval
            if (pickupTime.Minutes % 30 != 0 || pickupTime.Seconds != 0)
                return false;

            // Count existing orders for this pickup slot
            int ordersInSlot = OrderService.OrdersMaster.Count(order =>
                order.PickupTime.PickupDateTime == selectedPickupTime.PickupDateTime);

            // Maximum of 4 orders per slot
            return ordersInSlot < 4;
        }
    }
}
