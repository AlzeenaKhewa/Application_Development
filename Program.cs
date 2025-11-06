using System;
using System.Collections.Generic;

namespace Workshop2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Workshop 2 Tasks\n");

            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
            Task6();

            Console.WriteLine("\nEnd of All Tasks of Workshop2");
        }

        //Task 1
        static void Task1()
        {
            string userName = "Alzeena";
            int luckyNumber = 3;
            string greeting = $"Hello, {userName}! Your lucky number is {luckyNumber}.";
            Console.WriteLine(greeting);
        }

        //Task 2
        static void Task2()
        {
            Console.WriteLine("\n--- Task 2 ---");

            double radius = 5.0;
            double area = Circle.CalculateArea(radius);
            double perimeter = Circle.CalculatePerimeter(radius);

            Console.WriteLine($"PI Value: {Circle.Pi}");
            Console.WriteLine($"Radius: {radius}");
            Console.WriteLine($"Area: {area}");
            Console.WriteLine($"Perimeter: {perimeter}");
        }

        // Circle class for Task 2
        internal class Circle
        {
            public const double Pi = 3.14;

            public static double CalculateArea(double radius)
            {
                return Pi * radius * radius;
            }

            public static double CalculatePerimeter(double radius)
            {
                return 2 * Pi * radius;
            }
        }


        //Task 3
        static void Task3()
        {
            Console.WriteLine("\n--- Task 3 ---");

            byte b = 205;
            short alzeena = 32767;
            int i = 22;
            long l = 986789237L;
            float f = 3.14f;
            double d = 3.14;
            decimal dec = 3.14m;
            char c = 'A';
            bool isTrue = true;

            int originalInt = 58;
            string originalIntToString = originalInt.ToString();
            Console.WriteLine($"\nThe original value of integer was {originalInt} and after string conversion the value is {originalIntToString}");

            string originalString = "3.14";
            double originalStringToDouble = Convert.ToDouble(originalString);
            Console.WriteLine($"\nThe original value of string was {originalString} and after double conversion the value is {originalStringToDouble}");

            Console.WriteLine();
            Console.WriteLine($"Byte variable: {b} (Type: {b.GetType()})");
            Console.WriteLine($"Short variable: {alzeena} (Type: {alzeena.GetType()})");
            Console.WriteLine($"Integer variable: {i} (Type: {i.GetType()})");
            Console.WriteLine($"Long variable: {l} (Type: {l.GetType()})");
            Console.WriteLine($"Float variable: {f} (Type: {f.GetType()})");
            Console.WriteLine($"Double variable: {d} (Type: {d.GetType()})");
            Console.WriteLine($"Decimal variable: {dec} (Type: {dec.GetType()})");
            Console.WriteLine($"Character variable: {c} (Type: {c.GetType()})");
            Console.WriteLine($"Boolean variable: {isTrue} (Type: {isTrue.GetType()})");
        }


        //Task 4
        static void Task4()
        {
            Console.WriteLine("\n--- Task 4 ---");

            int[] numbers = { 3, 29, 22, 15, 7 };

            Console.WriteLine("Original: " + string.Join(", ", numbers));

            Array.Sort(numbers);
            Console.WriteLine("Sorted: " + string.Join(", ", numbers));

            Array.Reverse(numbers);
            Console.WriteLine("Reversed: " + string.Join(", ", numbers));

            Console.WriteLine("\nEach element:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"Index {i}: {numbers[i]}");
            }

            int find = 3;
            int position = Array.IndexOf(numbers, find);
            Console.WriteLine($"\n{find} is at index {position}");
        }

        //Task 5
        static void Task5()
        {
            DateTime birthdate = new DateTime(2005, 05, 19);
            DateTime currentDate = DateTime.Now;

            TimeSpan ageSpan = currentDate - birthdate;
            int ageInYears = ageSpan.Days / 365;

            Console.WriteLine("My Birthdate: " + birthdate.ToShortDateString());
            Console.WriteLine("Current Date: " + currentDate.ToShortDateString());
            Console.WriteLine("My Age: " + ageInYears + " years");

            DateTime newDate = birthdate.AddDays(10);
            Console.WriteLine("\nBirthdate + 10 days: " + newDate.ToShortDateString());
        }

        //Task 6
        static void Task6()
        {
            List<string> fruits = new List<string> { "Apple", "Mango", "Banana" };

            Console.WriteLine("Original Fruits:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            fruits.Add("Orange");
            Console.WriteLine("\nAfter adding Orange:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            fruits.Remove("Banana");
            Console.WriteLine("\nAfter removing Banana:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
            {
                {1, "Apple"},
                {2, "Mango"},
                {3, "Banana"}
            };

            Console.WriteLine("\n\nFruit Dictionary:");
            foreach (var item in fruitDictionary)
            {
                Console.WriteLine("ID: " + item.Key + " - Fruit: " + item.Value);
            }

            fruitDictionary.Add(4, "Orange");
            Console.WriteLine("\nAfter adding Orange:");
            foreach (var item in fruitDictionary)
            {
                Console.WriteLine("ID: " + item.Key + " - Fruit: " + item.Value);
            }
        }
    }
}
