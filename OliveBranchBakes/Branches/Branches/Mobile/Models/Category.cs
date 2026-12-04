using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Models
{
    public class Category
    {
        public string Name { get; set; } = "";
        public int Id { get; set; } = 0;
        public Category(string name, int id)
        {
            Name = name;
            Id = id;
        }
    }
}
