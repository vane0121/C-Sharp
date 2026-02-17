using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            // ========================
            // DO WHILE LOOP
            // ========================
            Console.WriteLine("\n--- DO WHILE LOOP (runs at least once) ---");
            int i = 0;
            do
            {
                Console.WriteLine("i = " + i);
                i++;
            }
            while (i < 3);

            // ========================
            // WHILE LOOP
            // ========================
            Console.WriteLine("\n--- WHILE LOOP (checks condition first) ---");
            int j = 0;
            while (j < 7)
            {
                Console.WriteLine("j = " + j);
                j++;
            }

            // ========================
            // FOR LOOP
            // ========================
            Console.WriteLine("\n--- FOR LOOP ---");
            for (int k = 2; k < 5; k++)
            {
                Console.WriteLine("k = " + k);
            }

            // ========================
            // NESTED LOOPS
            // ========================
            Console.WriteLine("\n--- NESTED LOOPS ---");
            for (int m = 1; m <= 2; m++)
            {
                Console.WriteLine("Outer loop: " + m);

                for (int n = 1; n <= 3; n++)
                {
                    Console.WriteLine("  Inner loop: " + n);
                }
            }

            // ========================
            // FOREACH LOOP
            // ========================
            Console.WriteLine("\n--- FOREACH LOOP (arrays/collections) ---");
            string[] cars = { "Volvo", "Toyota", "Mitsubishi", "Kia" };
            foreach (string car in cars)
            {
                Console.WriteLine("Car: " + car);
            }

            // ========================
            // BREAK IN FOR LOOP
            // ========================
            Console.WriteLine("\n--- BREAK (stops loop when p == 4) ---");
            for (int p = 0; p < 10; p++)
            {
                if (p == 4)
                    break;

                Console.WriteLine("p = " + p);
            }

            // ========================
            // CONTINUE IN FOR LOOP
            // ========================
            Console.WriteLine("\n--- CONTINUE (skips when q == 4) ---");
            for (int q = 0; q < 10; q++)
            {
                if (q == 4)
                    continue;

                Console.WriteLine("q = " + q);
            }

            // ========================
            // BREAK IN WHILE LOOP
            // ========================
            Console.WriteLine("\n--- BREAK IN WHILE LOOP ---");
            int r = 0;
            while (r < 10)
            {
                Console.WriteLine("r = " + r);
                r++;

                if (r == 4)
                    break;
            }

            // ========================
            // CONTINUE IN WHILE LOOP
            // ========================
            Console.WriteLine("\n--- CONTINUE IN WHILE LOOP ---");
            int s = 0;
            while (s <= 10)
            {
                s++;

                if (s == 4)
                    continue;

                Console.WriteLine("s = " + s);
            }

            // ========================
            // DATA TYPES & INTERPOLATION
            // ========================
            Console.WriteLine("\n--- DATA TYPES & STRING INTERPOLATION ---");
            string name = "Vane";
            int age = 40;
            bool isProgrammer = true;

            string role = isProgrammer ? "Programmer" : "Designer";
            Console.WriteLine($"Name: {name}, Age: {age}, Role: {role}");

            // ========================
            // SWITCH STATEMENT
            // ========================
            Console.WriteLine("\n--- SWITCH STATEMENT ---");
            string country = "b";
            switch (country)
            {
                case "a":
                    Console.WriteLine("I'm from USA");
                    break;

                case "b":
                    Console.WriteLine("I'm from the Philippines");
                    break;

                default:
                    Console.WriteLine("Country not recognized");
                    break;
            }

            // ========================
            // TYPE CASTING
            // ========================
            Console.WriteLine("\n--- TYPE CASTING ---");
            int myInt = 89;
            double myDouble = 99.78;
            bool myBool = true;

            Console.WriteLine("Int to String: " + Convert.ToString(myInt));
            Console.WriteLine("Int to Double: " + Convert.ToDouble(myInt));
            Console.WriteLine("Double to Int: " + Convert.ToInt32(myDouble));
            Console.WriteLine("Bool to String: " + Convert.ToString(myBool));

            // ========================
            // IF / ELSE IF / ELSE
            // ========================
            Console.WriteLine("\n--- IF / ELSE IF / ELSE ---");
            string time = "6AM";

            if (time == "6AM")
                Console.WriteLine("Good morning!");
            else if (time == "1PM")
                Console.WriteLine("Good afternoon!");
            else
                Console.WriteLine("Good evening!");

            // ========================
            // MATH FUNCTIONS
            // ========================
            Console.WriteLine("\n--- MATH METHODS ---");
            Console.WriteLine("Max: " + Math.Max(1, 9));
            Console.WriteLine("Min: " + Math.Min(1, 9));
            Console.WriteLine("Sqrt: " + Math.Sqrt(9));
            Console.WriteLine("Abs: " + Math.Abs(-89));
            Console.WriteLine("Round: " + Math.Round(57.8980));

            // ========================
            // STRING ACCESS
            // ========================
            Console.WriteLine("\n--- STRING ACCESS ---");
            string myWord = "Raizza";
            Console.WriteLine("Character at index 3: " + myWord[3]);

            // ========================
            // ARRAYS
            // ========================
            Console.WriteLine("\n--- ARRAYS ---");
            string[] beatles = { "John", "Paul", "George", "Ringo" };
            int[] myBeatlesAge = { 21, 20, 19, 22 };

            Console.WriteLine("Favorite Beatle: " + beatles[0]);
            Console.WriteLine("Total members: " + beatles.Length);
        }
    }
}
