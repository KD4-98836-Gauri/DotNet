 using System;
namespace _02_Self_Study
{


  
        // 1. Static and Instance Constructor
        class Student
        {
            static Student()
            {
                Console.WriteLine("Static Constructor Called");
            }

            public Student()
            {
                Console.WriteLine("Instance Constructor Called");
            }
        }

        // 2. Constructor Chaining using this() and base()
        class Person
        {
            public Person(string name)
            {
                Console.WriteLine("Parent Constructor: " + name);
            }
        }

        class Employee : Person
        {
            public Employee() : this("Aniket")
            {
                Console.WriteLine("Default Employee Constructor");
            }

            public Employee(string name) : base(name)
            {
                Console.WriteLine("Parameterized Employee Constructor");
            }
        }

        // 3. Method Overriding
        class Animal
        {
            public virtual void Sound()
            {
                Console.WriteLine("Animal Makes Sound");
            }
        }

        class Dog : Animal
        {
            public override void Sound()
            {
                Console.WriteLine("Dog Barks");
            }
        }

        // 4. Method Hiding using new
        class Parent
        {
            public void Show()
            {
                Console.WriteLine("Parent Show Method");
            }
        }

        class Child : Parent
        {
            public new void Show()
            {
                Console.WriteLine("Child Show Method");
            }
        }

        // 5. Singleton Pattern
        class Singleton
        {
            private static Singleton instance;

            private Singleton()
            {
                Console.WriteLine("Singleton Object Created");
            }

            public static Singleton GetInstance()
            {
                if (instance == null)
                {
                    instance = new Singleton();
                }

                return instance;
            }
        }

        // 6. Template Method Pattern
        abstract class Report
        {
            public void GenerateReport()
            {
                Create();
                Parse();
                Validate();
                Save();
            }

            protected abstract void Create();
            protected abstract void Parse();
            protected abstract void Validate();
            protected abstract void Save();
        }

        class PdfReport : Report
        {
            protected override void Create()
            {
                Console.WriteLine("Creating PDF");
            }

            protected override void Parse()
            {
                Console.WriteLine("Parsing PDF");
            }

            protected override void Validate()
            {
                Console.WriteLine("Validating PDF");
            }

            protected override void Save()
            {
                Console.WriteLine("Saving PDF");
            }
        }

        // Main Program
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("1. STATIC AND INSTANCE CONSTRUCTOR");

                Student s1 = new Student();
                Student s2 = new Student();

                Console.WriteLine("\n2. CONSTRUCTOR CHAINING");

                Employee e = new Employee();

                Console.WriteLine("\n3. METHOD OVERRIDING");

                Animal a = new Dog();
                a.Sound();

                Console.WriteLine("\n4. METHOD HIDING");

                Parent p = new Child();
                p.Show();

                Child c = new Child();
                c.Show();

                Console.WriteLine("\n5. SINGLETON PATTERN");

                Singleton obj1 = Singleton.GetInstance();
                Singleton obj2 = Singleton.GetInstance();

                Console.WriteLine(obj1 == obj2);

                Console.WriteLine("\n6. TEMPLATE METHOD PATTERN");

                Report report = new PdfReport();
                report.GenerateReport();
            }
        }
    


}
