using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            MethodsDemo();
            ReturnValuesDemo();
            NamedArgumentsDemo();
            MethodOverloadingDemo();
            OopDemo();
            ConstructorsDemo();
            AccessModifiersDemo();
            PropertiesDemo();
            InheritanceDemo();

            Console.WriteLine("\n--- END OF PROGRAM ---");
            Console.ReadKey();
        }

        // ========================
        // METHODS
        // ========================
        static void MethodsDemo()
        {
            Console.WriteLine("\n--- METHODS ---");

            string[] names = { "Liam", "Jenny", "Anja" };
            foreach (string name in names)
                PrintName(name);
        }

        static void PrintName(string fname)
        {
            Console.WriteLine($"{fname} Refsnes");
        }

        // ========================
        // RETURN VALUES
        // ========================
        static void ReturnValuesDemo()
        {
            Console.WriteLine("\n--- RETURN VALUES ---");
            int result = Add(5, 3);
            Console.WriteLine("Result: " + result);
        }

        static int Add(int x, int y)
        {
            return x + y;
        }

        // ========================
        // NAMED ARGUMENTS
        // ========================
        static void NamedArgumentsDemo()
        {
            Console.WriteLine("\n--- NAMED ARGUMENTS ---");
            Children(child3: "John", child1: "Liam", child2: "Jenny");
        }

        static void Children(string child1, string child2, string child3)
        {
            Console.WriteLine("Youngest child: " + child3);
        }

        // ========================
        // METHOD OVERLOADING
        // ========================
        static void MethodOverloadingDemo()
        {
            Console.WriteLine("\n--- METHOD OVERLOADING ---");
            Console.WriteLine(Plus(4, 5));
            Console.WriteLine(Plus(4.5, 5.2));
        }

        static int Plus(int x, int y) => x + y;
        static double Plus(double x, double y) => x + y;

        // ========================
        // OOP
        // ========================
        static void OopDemo()
        {
            Console.WriteLine("\n--- OOP ---");
            Car car1 = new Car("Red");
            Car car2 = new Car("Blue");

            car1.ShowColor();
            car2.ShowColor();
        }

        // ========================
        // CONSTRUCTORS
        // ========================
        static void ConstructorsDemo()
        {
            Console.WriteLine("\n--- CONSTRUCTORS ---");
            Car ford = new Car("Mustang");
            ford.ShowColor();
        }

        // ========================
        // ACCESS MODIFIERS
        // ========================
        static void AccessModifiersDemo()
        {
            Console.WriteLine("\n--- ACCESS MODIFIERS ---");
            Person p = new Person();
            p.Name = "Vane";
            Console.WriteLine(p.Name);
        }

        // ========================
        // PROPERTIES
        // ========================
        static void PropertiesDemo()
        {
            Console.WriteLine("\n--- PROPERTIES ---");
            Person p = new Person { Name = "Vanessa" };
            Console.WriteLine(p.Name);
        }

        // ========================
        // INHERITANCE
        // ========================
        static void InheritanceDemo()
        {
            Console.WriteLine("\n--- INHERITANCE ---");
            SportsCar car = new SportsCar();
            car.Honk();
            Console.WriteLine(car.Brand + " " + car.Model);
        }
    }

    // ========================
    // CLASSES
    // ========================
    class Car
    {
        private string color;

        public Car(string color)
        {
            this.color = color;
        }

        public void ShowColor()
        {
            Console.WriteLine("Car color: " + color);
        }
    }

    class Person
    {
        public string Name { get; set; }
    }

    class Vehicle
    {
        public string Brand = "Ford";
        public void Honk() => Console.WriteLine("Tuut Tuut!");
    }

    class SportsCar : Vehicle
    {
        public string Model = "Mustang";
    }
}
