using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Models
{
    public class Product
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int CategoryId { get; set; } = 0;
        public decimal Price { get; set; }
        public string Allergies { get; set; } = "";
        public bool IsInSeason
        {
            get
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                return (today.Month >= SeasonStart.Month && today.Month <= SeasonEnd.Month) && (today.Day >= SeasonStart.Day && today.Day <= SeasonEnd.Day);
            }
        }
        public DateOnly SeasonStart { get; set; } = new DateOnly(2000, 1, 1);
        public DateOnly SeasonEnd { get; set; } = new DateOnly(2000, 12, 31);
    }
}
