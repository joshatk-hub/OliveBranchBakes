using OliveBranchBakes.Branches.Mobile.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Services
{
    public class SchedulingService
    {
        public static List<PickupTime> pickupSlotsMaster = new List<PickupTime>();
        //public static List<PickupTime> PopulatePickupSlots()
        //{
        //    DateTime today = DateTime.Today;
        //    for (int i = 0; i < 7; i++)
        //    {
        //        DateTime date = today.AddDays(i);
        //        pickupSlotsMaster.Add(new PickupTime(date, new TimeSpan(9, 0, 0), new TimeSpan(11, 0, 0)));
        //        pickupSlotsMaster.Add(new PickupTime(date, new TimeSpan(11, 0, 0), new TimeSpan(13, 0, 0)));
        //        pickupSlotsMaster.Add(new PickupTime(date, new TimeSpan(13, 0, 0), new TimeSpan(15, 0, 0)));
        //        pickupSlotsMaster.Add(new PickupTime(date, new TimeSpan(15, 0, 0), new TimeSpan(17, 0, 0)));
        //    }
        //    return pickupSlotsMaster;
        //}
    }
}
