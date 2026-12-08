using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Branches.Montgomery.Models
{
    public class BakeryItem
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string AllergenNotice { get; set; }
        public bool ContainsNuts { get; set; }
        public bool IsAvailable { get; set; }
    }
}
