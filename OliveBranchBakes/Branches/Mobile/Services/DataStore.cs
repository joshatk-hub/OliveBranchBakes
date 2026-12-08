using OliveBranchBakes.Branches.Mobile.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace OliveBranchBakes.Branches.Mobile.Services
{
    public class DataStore
    {
        private static string CustomerFile = "customers.json";
        private static string OrderFile = "orders.json";
        private static string MenuFile = "menuitems.json";
        public static void SaveCustomers(List<Customer> customers)
        {
            Save(CustomerFile, customers);
        }

        public static List<Customer> LoadCustomers()
        {
            if (!File.Exists("customers.json"))
            {
                return new List<Customer>()
                {
                    new Customer
                    {
                        Name = "Jacob",
                        Email = "jacob@example.com",
                        Phone = "555-1234",
                        PasswordHash = AccountService.HashPassword("supersecurepassword"),
                    }
                };
            }
            return Load<List<Customer>>(CustomerFile)
                   ?? new List<Customer>();
        }

        public static void SaveOrders(List<Order> orders)
        {
            Save(OrderFile, orders);
        }

        public static List<Order> LoadOrders()
        {
            return Load<List<Order>>(OrderFile)
                   ?? new List<Order>();
        }
        public static void SaveProducts(List<Product> products)
        {
            Save(MenuFile, products);
        }
        public static List<Product> LoadProducts()
        {
            if (!File.Exists("menu.json"))
            {
                return new List<Product>()
                {
                    new Product
                    {
                        Name = "Sourdough Loaf",
                        Description = "Traditional artisan sourdough loaf with a crisp crust and tangy flavor.",
                        Price = 7.50m,
                        Allergies = "Wheat, Gluten",
                        CategoryId = 1
                    },

                    new Product
                    {
                        Name = "Pumpkin Swirl Bread",
                        Description = "Soft seasonal bread swirled with pumpkin and warm spices.",
                        Price = 8.50m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs",
                        CategoryId = 1
                    },

                    new Product
                    {
                        Name = "French Bread",
                        Description = "Classic French-style bread with a crunchy crust and soft interior.",
                        Price = 5.50m,
                        Allergies = "Wheat, Gluten",
                        CategoryId = 1
                    },

                    new Product
                    {
                        Name = "Dinner Rolls Dozen",
                        Description = "Twelve fluffy dinner rolls baked fresh daily.",
                        Price = 6.00m,
                        Allergies = "Wheat, Gluten, Dairy",
                        CategoryId = 1
                    },

                    new Product
                    {
                        Name = "Chocolate Chip Cookie",
                        Description = "Soft cookie loaded with semi-sweet chocolate chips.",
                        Price = 2.25m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs, Soy",
                        CategoryId = 2
                    },

                    new Product
                    {
                        Name = "Sugar Cookie",
                        Description = "Classic buttery sugar cookie with a soft center.",
                        Price = 2.00m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs",
                        CategoryId = 2
                    },

                    new Product
                    {
                        Name = "Oatmeal Raisin Cookie",
                        Description = "Chewy oatmeal cookie packed with raisins and cinnamon.",
                        Price = 2.25m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs",
                        CategoryId = 2
                    },

                    new Product
                    {
                        Name = "Blueberry Muffin",
                        Description = "Moist muffin bursting with fresh blueberries.",
                        Price = 3.00m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs",
                        CategoryId = 3
                    },

                    new Product
                    {
                        Name = "Banana Nut Muffin",
                        Description = "Banana muffin topped with crunchy walnuts.",
                        Price = 3.25m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs, Tree Nuts",
                        CategoryId = 3
                    },

                    new Product
                    {
                        Name = "Double Chocolate Muffin",
                        Description = "Rich chocolate muffin with chocolate chips throughout.",
                        Price = 3.50m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs, Soy",
                        CategoryId = 3
                    },

                    new Product
                    {
                        Name = "Cinnamon Roll",
                        Description = "Soft cinnamon roll finished with sweet icing.",
                        Price = 3.75m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs",
                        CategoryId = 4
                    },

                    new Product
                    {
                        Name = "Apple Turnover",
                        Description = "Flaky pastry filled with cinnamon-spiced apples.",
                        Price = 4.50m,
                        Allergies = "Wheat, Gluten, Dairy",
                        CategoryId = 4
                    },

                    new Product
                    {
                        Name = "Danish",
                        Description = "Light and flaky pastry with sweet filling.",
                        Price = 4.25m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs",
                        CategoryId = 4
                    },

                    new Product
                    {
                        Name = "Custom Decorated Cake",
                        Description = "Custom cake decorated to customer specifications.",
                        Price = 45.00m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs",
                        CategoryId = 6
                    },

                    new Product
                    {
                        Name = "Vanilla Celebration Cake",
                        Description = "Classic vanilla layer cake with buttercream frosting.",
                        Price = 35.00m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs",
                        CategoryId = 6
                    },

                    new Product
                    {
                        Name = "Apple Pie 9 inch",
                        Description = "Traditional apple pie made with cinnamon-spiced apples.",
                        Price = 22.00m,
                        Allergies = "Wheat, Gluten, Dairy",
                        CategoryId = 5
                    },

                    new Product
                    {
                        Name = "Pecan Pie 9 inch (Limited-Time)",
                        Description = "Holiday pecan pie baked with a rich caramel filling and toasted pecans.",
                        Price = 24.00m,
                        Allergies = "Wheat, Gluten, Dairy, Eggs, Tree Nuts",
                        CategoryId = 5,
                        SeasonStart = new DateOnly(2000, 11, 1),
                        SeasonEnd = new DateOnly(2000, 12, 31)
                    }
                };
            }
            return Load<List<Product>>(MenuFile)
                   ?? new List<Product>();
        }

        private static void Save<T>(string file, T data)
        {
            string json = JsonSerializer.Serialize(data,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(file, json);
        }

        private static T? Load<T>(string file)
        {
            if (!File.Exists(file))
                return default;

            string json = File.ReadAllText(file);

            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
