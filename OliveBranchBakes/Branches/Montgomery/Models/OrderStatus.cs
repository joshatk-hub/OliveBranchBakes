using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Branches.Montgomery.Models
{
    public enum OrderStatus
    {
        Pending,
        InPreparation,
        ReadyForPickup,
        Completed,
        Cancelled
    }
}
