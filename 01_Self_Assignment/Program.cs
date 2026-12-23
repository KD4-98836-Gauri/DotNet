namespace _01_Self_Assignment
{
    class Calculator
    {
        public Calculator()
        {
            Console.WriteLine("Object Created");
        }

        public int Add(int a, int b)
        {
            return a + b;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator c = new Calculator();

            // Method Call
            int result = c.Add(10, 20);

            Console.WriteLine(result);

            // Exception Handling
            try
            {
                int a = 10;
                int b = 0;

                int ans = a / b;
                Console.WriteLine(ans);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Cannot divide by zero");
            }
        }
    }
}
