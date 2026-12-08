using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Models
{
    public class Customer : User
    {
        public List<Order> Orders { get; set; }
    }
}
