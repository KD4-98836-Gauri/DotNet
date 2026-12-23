    using System.Collections.Generic;
    using System;
namespace _03_Self_Assignment
{


    // Product class implementing IComparable
    class Product : IComparable<Product>
    {
        public int Id;
        public string Name;
        public double Price;

        public Product(int id, string name, double price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        // Sorting by Name using IComparable
        public int CompareTo(Product other)
        {
            return Name.CompareTo(other.Name);
        }

        public override string ToString()
        {
            return $"{Id} - {Name} - Rs.{Price}";
        }
    }

    // IComparer implementation: Sorting by Price
    class PriceComparer : IComparer<Product>
    {
        public int Compare(Product x, Product y)
        {
            return x.Price.CompareTo(y.Price);
        }
    }

    // Shopping Cart Item
    class CartItem
    {
        public Product Product;
        public int Quantity;

        public CartItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        public double GetTotal()
        {
            return Product.Price * Quantity;
        }
    }

    class Program
    {
        // Generic sorting using IComparable
        static void SortUsingComparable<T>(T[] items)
            where T : IComparable<T>
        {
            Array.Sort(items);
        }

        // Generic sorting using IComparer
        static void SortUsingComparer<T>(T[] items, IComparer<T> comparer)
        {
            Array.Sort(items, comparer);
        }

        static void Main()
        {
            // 1. SHOPPING CART USING COLLECTIONS

            Console.WriteLine("===== SHOPPING CART =====");

            Product p1 = new Product(1, "Laptop", 50000);
            Product p2 = new Product(2, "Mouse", 500);
            Product p3 = new Product(3, "Keyboard", 1500);

            // Dictionary: Product catalog
            Dictionary<int, Product> catalog = new Dictionary<int, Product>();

            catalog.Add(p1.Id, p1);
            catalog.Add(p2.Id, p2);
            catalog.Add(p3.Id, p3);

            // List: Shopping cart
            List<CartItem> cart = new List<CartItem>();

            cart.Add(new CartItem(catalog[1], 1));
            cart.Add(new CartItem(catalog[2], 2));
            cart.Add(new CartItem(catalog[3], 1));

            double grandTotal = 0;

            foreach (CartItem item in cart)
            {
                Console.WriteLine(
                    $"{item.Product.Name} x {item.Quantity} = Rs.{item.GetTotal()}");

                grandTotal += item.GetTotal();
            }

            Console.WriteLine("Grand Total: Rs." + grandTotal);


            // 2. GENERIC SORTING USING IComparable

            Console.WriteLine("\n===== ICOMPARABLE SORTING =====");

            Product[] products = { p1, p2, p3 };

            SortUsingComparable(products);

            Console.WriteLine("Sorted by Name:");

            foreach (Product p in products)
            {
                Console.WriteLine(p);
            }


            // 3. GENERIC SORTING USING IComparer

            Console.WriteLine("\n===== ICOMPARER SORTING =====");

            Product[] products2 = { p1, p2, p3 };

            SortUsingComparer(products2, new PriceComparer());

            Console.WriteLine("Sorted by Price:");

            foreach (Product p in products2)
            {
                Console.WriteLine(p);
            }


            // 4. COLLECTIONS EXAMPLES

            Console.WriteLine("\n===== COLLECTIONS =====");

            // LIST
            List<string> names = new List<string>();

            names.Add("Aniket");
            names.Add("Rahul");
            names.Add("Amit");

            Console.WriteLine("\nList:");

            foreach (string name in names)
                Console.WriteLine(name);


            // DICTIONARY
            Dictionary<int, string> students = new Dictionary<int, string>();

            students.Add(101, "Aniket");
            students.Add(102, "Rahul");

            Console.WriteLine("\nDictionary:");

            foreach (var student in students)
                Console.WriteLine(student.Key + " : " + student.Value);


            // QUEUE (FIFO)
            Queue<string> orders = new Queue<string>();

            orders.Enqueue("Order 1");
            orders.Enqueue("Order 2");
            orders.Enqueue("Order 3");

            Console.WriteLine("\nQueue:");

            Console.WriteLine("Processed: " + orders.Dequeue());


            // STACK (LIFO)
            Stack<string> history = new Stack<string>();

            history.Push("Page 1");
            history.Push("Page 2");
            history.Push("Page 3");

            Console.WriteLine("\nStack:");

            Console.WriteLine("Last Visited: " + history.Pop());


            // HASHSET (Unique Elements)
            HashSet<string> categories = new HashSet<string>();

            categories.Add("Electronics");
            categories.Add("Clothing");
            categories.Add("Electronics");

            Console.WriteLine("\nHashSet:");

            foreach (string category in categories)
                Console.WriteLine(category);
        }
    }

}
