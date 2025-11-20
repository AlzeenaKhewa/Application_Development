using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop4
{
    public class Debugging
    {
        public void CalculatePercentage()
        {
            Console.Write("Enter marks: ");
            int.TryParse(Console.ReadLine(), out int marks);

            Console.Write("Enter total: ");
            int.TryParse(Console.ReadLine(), out int total);

            // convert to double for accurate calculation
            double percentage = (double)marks / total * 100;

            Console.WriteLine("Percentage: " + percentage);
        }
    }
}
