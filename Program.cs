using System.Numerics;

namespace Workshop4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TASK 1
            Console.WriteLine("Task 1: Class, Object & Fields");
            Student s1 = new Student();
            s1.Name = "Algina";
            s1.Age = 20;
            s1.Program = "Computing";
            s1.DisplayInfo();

            Student s2 = new Student();
            s2.Name = "Aagya";
            s2.Age = 21;
            s2.Program = "AI";
            s2.DisplayInfo();

            Console.WriteLine("College: " + Student.college);


            // TASK 2
            Console.WriteLine("\nTask 2: Methods & Return Types");
            Calculator calc = new Calculator();
            calc.PrintWelcome();
            Console.WriteLine("Addition: " + calc.Add(10, 5));
            Console.WriteLine("Multiply: " + calc.Multiply(10));
            Console.WriteLine("Multiply (10,5): " + calc.Multiply(10, 5));


            // TASK 3
            Console.WriteLine("\nTask 3: Parameter Types");
            ParameterDemo pd = new ParameterDemo();

            int number = 20;
            pd.Increase(ref number);
            Console.WriteLine("After Increase: " + number);

            pd.GetFullName(out string fullName);
            Console.WriteLine("Full Name: " + fullName);
            Console.WriteLine("SumAll: " + pd.SumAll(5, 10, 20));


            // TASK 4
            Console.WriteLine("\nTask 4: Constructors");
            Player p1 = new Player();
            Player p2 = new Player("Hero", 10, 99.9);
            p2.PrintPlayer();


            // TASK 5
            Console.WriteLine("\nTask 5: Enums & Records");
            Console.Write("Enter a day: ");
            string? input = Console.ReadLine();
            string day = input?.ToLower() ?? "";    //Handle null case

            if (day == "friday" || day == "saturday")
                Console.WriteLine("It is: " + DayType.Weekend);
            else
                Console.WriteLine("It is: " + DayType.Weekday);

            Book b1 = new Book("C# Programming", "Numa Limbu", 999);
            Book b2 = b1 with { title = "Advanced C#", price = 1299 };

            Console.WriteLine(b1);
            var (title, author, price) = b2;
            Console.WriteLine($"{title}, {author}, {price}");


            // TASK 6
            Console.WriteLine("\nTask 6: Debugging Task");
            Debugging debug = new Debugging();
            debug.CalculatePercentage();
        }
    }
}
