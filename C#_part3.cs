using System;
using System.Collections.Generic;
using System.IO;

namespace OOPReview
{
    class Program
    {
        static void Main(string[] args)
        {
            PolymorphismDemo();
            AbstractionDemo();
            InterfaceDemo();
            EnumDemo();
            FilesDemo();
            ExceptionDemo();

            Console.WriteLine("\n--- END OF DEMO ---");
            Console.ReadKey();
        }

        // ========================
        // POLYMORPHISM
        // ========================
        static void PolymorphismDemo()
        {
            Console.WriteLine("\n--- POLYMORPHISM ---");

            List<Animal> animals = new List<Animal>
            {
                new Dog(),
                new Cat()
            };

            foreach (Animal animal in animals)
            {
                animal.MakeSound();
            }
        }

        // ========================
        // ABSTRACTION
        // ========================
        static void AbstractionDemo()
        {
            Console.WriteLine("\n--- ABSTRACTION ---");

            Shape circle = new Circle(5);
            Shape rectangle = new Rectangle(4, 6);

            Console.WriteLine($"Circle Area: {circle.CalculateArea():F2}");
            Console.WriteLine($"Rectangle Area: {rectangle.CalculateArea()}");

            circle.DisplayShapeInfo();
        }

        // ========================
        // INTERFACE
        // ========================
        static void InterfaceDemo()
        {
            Console.WriteLine("\n--- INTERFACE ---");

            ILogger logger1 = new ConsoleLogger();
            ILogger logger2 = new FileLogger();

            logger1.Log("This message goes to the console.");
            logger2.Log("This message goes to a simulated file.");

            LogSystemMessage(logger1, "System started.");
            LogSystemMessage(logger2, "System shut down.");
        }

        static void LogSystemMessage(ILogger logger, string message)
        {
            logger.Log($"[SYSTEM MESSAGE]: {message}");
        }

        // ========================
        // ENUM
        // ========================
        static void EnumDemo()
        {
            Console.WriteLine("\n--- ENUM ---");

            StatusCode status = StatusCode.NotFound;

            switch (status)
            {
                case StatusCode.OK:
                    Console.WriteLine("Status is OK (200)");
                    break;
                case StatusCode.Created:
                    Console.WriteLine("Status is Created (201)");
                    break;
                case StatusCode.NotFound:
                    Console.WriteLine("Status is Not Found (404)");
                    break;
                case StatusCode.InternalServerError:
                    Console.WriteLine("Status is Internal Server Error (500)");
                    break;
            }

            int value = (int)StatusCode.InternalServerError;
            Console.WriteLine($"Integer value: {value}");

            StatusCode parsed = (StatusCode)Enum.Parse(typeof(StatusCode), "OK");
            Console.WriteLine($"Parsed enum: {parsed}");
        }

        // ========================
        // FILES
        // ========================
        static void FilesDemo()
        {
            Console.WriteLine("\n--- FILES ---");

            string path = "sample.txt";

            try
            {
                File.WriteAllText(path, "Hello World!");
                Console.WriteLine("File written.");

                string content = File.ReadAllText(path);
                Console.WriteLine($"File content: {content}");

                using (StreamWriter sw = File.AppendText(path))
                {
                    sw.WriteLine("Appended line.");
                }

                foreach (string line in File.ReadAllLines(path))
                {
                    Console.WriteLine(line);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                    Console.WriteLine("File deleted.");
                }
            }
        }

        // ========================
        // EXCEPTION HANDLING
        // ========================
        static void ExceptionDemo()
        {
            Console.WriteLine("\n--- Exceptions - Try..Catch ---");

            try
            {
                int result = 10 / 0;
                Console.WriteLine(result);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Cannot divide by zero.");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Try-catch finished.");
            }
        }
    }

    // ===== SUPPORTING CLASSES =====

    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Animal makes a sound");
        }
    }

    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Dog barks: Woof!");
        }
    }

    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Cat meows: Meow!");
        }
    }

    abstract class Shape
    {
        public abstract double CalculateArea();

        public void DisplayShapeInfo()
        {
            Console.WriteLine("This is a generic shape.");
        }
    }

    class Circle : Shape
    {
        private double radius;
        public Circle(double r) => radius = r;

        public override double CalculateArea()
        {
            return Math.PI * radius * radius;
        }
    }

    class Rectangle : Shape
    {
        private double width, height;
        public Rectangle(double w, double h)
        {
            width = w;
            height = h;
        }

        public override double CalculateArea()
        {
            return width * height;
        }
    }

    interface ILogger
    {
        void Log(string message);
    }

    class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[CONSOLE]: {message}");
        }
    }

    class FileLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[FILE]: {message}");
        }
    }

    enum StatusCode
    {
        OK = 200,
        Created = 201,
        NotFound = 404,
        InternalServerError = 500
    }
}
