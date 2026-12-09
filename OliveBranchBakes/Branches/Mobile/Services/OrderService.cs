using System;
using System.Collections.Generic;
using System.Text;
using OliveBranchBakes.Branches.Mobile.Models;

namespace OliveBranchBakes.Branches.Mobile.Services
{
    public class OrderService
    {
        public static List<Product> cartMaster = new List<Product>();
        public static List<OrderLine> CurrentOrder { get; set; } = new List<OrderLine>();
        public static List<Order> OrdersMaster { get; set; } = new List<Order>();
    }
}