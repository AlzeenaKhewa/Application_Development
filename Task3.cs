using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Workshop3
{
    public class AgeCategorizer
    {
        public void CategorizorAge()
        {
            int age;
            Console.Write("Enter your age: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out age))
            {
                if (age < 13)
                {
                    Console.WriteLine("Child");
                }
                else if (age >= 13 && age <= 19)
                {
                    Console.WriteLine("Teenager");
                }
                else 
                {
                    Console.WriteLine("Adult");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number for age.");
            }
        }
    }
}