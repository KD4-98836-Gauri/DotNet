namespace _05_Self_Assignment
{

    using System;
    using System.Collections.Generic;
    using System.Linq;

    // PRODUCT CLASS

    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

        public List<string> Tags { get; set; }

        public Product(int id, string name, string category,
                       double price, int quantity, List<string> tags)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
            Quantity = quantity;
            Tags = tags;
        }
    }

    class Program
    {
        static void Main()
        {
            // PRODUCT INVENTORY

            List<Product> products = new List<Product>()
        {
            new Product(1, "Laptop", "Electronics", 50000, 5,
                        new List<string>{"Computer", "Office"}),

            new Product(2, "Mouse", "Electronics", 500, 20,
                        new List<string>{"Computer", "Accessories"}),

            new Product(3, "Keyboard", "Electronics", 1500, 10,
                        new List<string>{"Computer", "Accessories"}),

            new Product(4, "T-Shirt", "Clothing", 800, 15,
                        new List<string>{"Fashion", "Men"}),

            new Product(5, "Jeans", "Clothing", 2000, 8,
                        new List<string>{"Fashion", "Men"}),

            new Product(6, "Shoes", "Footwear", 3000, 12,
                        new List<string>{"Fashion", "Sports"})
        };



            Console.WriteLine("===== PRODUCT INVENTORY =====");

            foreach (Product p in products)
            {
                Console.WriteLine(
                    $"{p.Id} {p.Name} {p.Category} Rs.{p.Price} Qty:{p.Quantity}");
            }


            // 2. FILTER PRODUCTS BY PRICE

            Console.WriteLine("\n===== FILTER BY PRICE =====");

            var filteredProducts = products.Where(p => p.Price > 1000);

            foreach (var p in filteredProducts)
            {
                Console.WriteLine(p.Name + " - Rs." + p.Price);
            }


            // 3. GROUP PRODUCTS BY CATEGORY

            Console.WriteLine("\n===== GROUP BY CATEGORY =====");

            var groupedProducts = products.GroupBy(p => p.Category);

            foreach (var group in groupedProducts)
            {
                Console.WriteLine("\nCategory: " + group.Key);

                foreach (var p in group)
                {
                    Console.WriteLine(p.Name);
                }
            }


            // 4. ORDER BY MULTIPLE FIELDS

            Console.WriteLine("\n===== ORDER BY MULTIPLE FIELDS =====");

            var sortedProducts = products
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.Price);

            foreach (var p in sortedProducts)
            {
                Console.WriteLine(
                    p.Category + " - " + p.Name + " - Rs." + p.Price);
            }


            // 5. AGGREGATE TOTALS

            Console.WriteLine("\n===== AGGREGATE TOTALS =====");

            Console.WriteLine("Total Products: " + products.Count());

            Console.WriteLine("Total Inventory Quantity: " +
                              products.Sum(p => p.Quantity));

            Console.WriteLine("Total Inventory Value: " +
                              products.Sum(p => p.Price * p.Quantity));

            Console.WriteLine("Average Price: " +
                              products.Average(p => p.Price));

            Console.WriteLine("Minimum Price: " +
                              products.Min(p => p.Price));

            Console.WriteLine("Maximum Price: " +
                              products.Max(p => p.Price));


            // 6A. SELECTMANY()

            Console.WriteLine("\n===== SELECTMANY =====");

            var allTags = products.SelectMany(p => p.Tags);

            foreach (var tag in allTags)
            {
                Console.WriteLine(tag);
            }


            // 6B. GROUPBY()

            Console.WriteLine("\n===== GROUPBY =====");

            var categorySummary = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalProducts = g.Count(),
                    TotalQuantity = g.Sum(p => p.Quantity)
                });

            foreach (var item in categorySummary)
            {
                Console.WriteLine(
                    $"{item.Category} : Products = {item.TotalProducts}, " +
                    $"Quantity = {item.TotalQuantity}");
            }


            // 6C. TODICTIONARY()

            Console.WriteLine("\n===== TODICTIONARY =====");

            Dictionary<int, Product> productDictionary =
                products.ToDictionary(p => p.Id);

            foreach (var item in productDictionary)
            {
                Console.WriteLine(
                    item.Key + " : " + item.Value.Name);
            }
        }
    }

}
