using System;
using System.Collections.Generic;
 using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop3
{
      public class Calculator
        {
            public int Add(int a, int b)
            {
                int result= a + b;
                return result;
            }
            public int Subtract(int a, int b)
            {
                int result = a - b;
                return result;
            }
            public int Multiply(int a, int b)
            {
                int result = a * b;
                return result;
            }
        public double Divide(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");
            }
            return (double)a / b;
        }
        public void OddevenFinder(int number)
        {
            if (number % 2 == 0)
            {
                Console.WriteLine($"{number} is even.");
            }
            else
            {
                Console.WriteLine($"{number} is odd.");
            }
        }
    }
}
