    using System.Collections.Generic;
    using System;
namespace _04_Self_Assignment
{


   
    // 1. CUSTOM EXCEPTION HIERARCHY
   

    class PaymentException : Exception
    {
        public PaymentException(string message) : base(message) { }
    }

    class InventoryException : Exception
    {
        public InventoryException(string message) : base(message) { }
    }

    class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }


  
    // 4. OBSERVER PATTERN USING INTERFACES
 

    interface IObserver
    {
        void Update(string message);
    }

    interface ISubject
    {
        void Subscribe(IObserver observer);
        void Unsubscribe(IObserver observer);
        void Notify(string message);
    }

    class Customer : IObserver
    {
        public string Name;

        public Customer(string name)
        {
            Name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine(Name + " received: " + message);
        }
    }

    class Order : ISubject
    {
        List<IObserver> observers = new List<IObserver>();

        public void Subscribe(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify(string message)
        {
            foreach (IObserver observer in observers)
            {
                observer.Update(message);
            }
        }
    }


    // 5. OBSERVER PATTERN USING EVENTS
    //    AND DELEGATES
    

    class Stock
    {
        // Delegate and Event
        public delegate void StockHandler(string message);

        public event StockHandler StockChanged;

        public void ChangeStock(string product)
        {
            Console.WriteLine("\nStock updated: " + product);

            // Notify subscribers
            StockChanged?.Invoke(product + " stock is updated!");
        }
    }

    class Subscriber
    {
        public string Name;

        public Subscriber(string name)
        {
            Name = name;
        }

        public void ReceiveNotification(string message)
        {
            Console.WriteLine(Name + " received: " + message);
        }
    }


 
    // MAIN PROGRAM


    class Program
    {
        static void Main()
        {
            
            // 1, 2. CUSTOM EXCEPTIONS
            //      AND MULTIPLE CATCH BLOCKS
            

            Console.WriteLine("===== CUSTOM EXCEPTIONS =====");

            try
            {
                int payment = 0;
                int stock = 5;
                string name = "";

                if (payment <= 0)
                    throw new PaymentException("Invalid payment amount!");

                if (stock <= 0)
                    throw new InventoryException("Product out of stock!");

                if (string.IsNullOrEmpty(name))
                    throw new ValidationException("Name cannot be empty!");
            }
            catch (PaymentException ex)
            {
                Console.WriteLine("Payment Error: " + ex.Message);
            }
            catch (InventoryException ex)
            {
                Console.WriteLine("Inventory Error: " + ex.Message);
            }
            catch (ValidationException ex)
            {
                Console.WriteLine("Validation Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("General Error: " + ex.Message);
            }


   
            // 3. INNER EXCEPTIONS
            
            Console.WriteLine("\n===== INNER EXCEPTION =====");

            try
            {
                try
                {
                    int a = 10;
                    int b = 0;

                    int result = a / b;
                }
                catch (DivideByZeroException ex)
                {
                    throw new Exception("Error while processing payment!", ex);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Outer Exception: " + ex.Message);

                Console.WriteLine(
                    "Inner Exception: " + ex.InnerException.Message);
            }


            
            // 4. OBSERVER USING INTERFACES
           

            Console.WriteLine("\n===== OBSERVER USING INTERFACES =====");

            Order order = new Order();

            Customer c1 = new Customer("Aniket");
            Customer c2 = new Customer("Rahul");

            order.Subscribe(c1);
            order.Subscribe(c2);

            order.Notify("Your order has been shipped!");


          
            // 5. OBSERVER USING EVENTS
            //    AND DELEGATES
            

            Console.WriteLine("\n===== OBSERVER USING EVENTS =====");

            Stock stockManager = new Stock();

            Subscriber s1 = new Subscriber("Aniket");
            Subscriber s2 = new Subscriber("Rahul");

            // Subscribe to event
            stockManager.StockChanged += s1.ReceiveNotification;
            stockManager.StockChanged += s2.ReceiveNotification;

            // Change stock and notify subscribers
            stockManager.ChangeStock("Laptop");

            // Unsubscribe
            stockManager.StockChanged -= s2.ReceiveNotification;

            stockManager.ChangeStock("Mouse");
        }
    }


}
