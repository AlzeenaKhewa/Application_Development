using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop3
{
    public class LoopOperations
    {
        public void CalculateSum()
        {
            Console.Write("Enter a number N to calculate the sum from 1 to N: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int N))
            {
                if (N < 1)
                {
                    Console.WriteLine("Please enter a positive integer.");
                    return;
                }

                int sum = 0;
                for (int i = 1; i <= N; i++)
                {
                    sum += i;
                }
                Console.WriteLine($"The sum from 1 to {N} is: {sum}");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }
        public void PrintNumbers()
        {
            Console.WriteLine("Numbers from 1 to 20 (skipping multiples of 4, stopping at 15):");
            int i = 1;
            while (i <= 20)
            {
                if (i == 15)
                {
                    break; 
                }
                if (i % 4 == 0)
                {
                    i++;
                    continue; 
                }
                Console.WriteLine(i);
                i++;
            }
        }
        public void SumArray()
        {
            int[] numbers = { 10, 25, 5, 30, 15 };
            int sum = 0;

            Console.WriteLine("Calculating the sum of array elements using a foreach loop.");
            Console.Write("Array elements: ");
            foreach (int number in numbers)
            {
                Console.Write($"{number} ");
                sum += number;
            }
            Console.WriteLine($"\nThe sum of all elements in the array is: {sum}");
        }
    }
}