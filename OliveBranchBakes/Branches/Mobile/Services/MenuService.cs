using OliveBranchBakes.Branches.Mobile.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Services
{
    public class MenuService
    {
        public static List<Product> menuListMaster = DataStore.LoadProducts();
        
        public static List<Category> categoriesMaster = new List<Category>
        {
            new Category("All", 0),
            new Category("Breads", 1),
            new Category("Cookies", 2),
            new Category("Muffins", 3),
            new Category("Pastries", 4),
            new Category("Pies", 5),
            new Category("Cakes", 6),
            new Category("Extras", 7)
        };
    }
}
