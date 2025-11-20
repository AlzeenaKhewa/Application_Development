using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop4
{
    public class ParameterDemo
    {
        public void Increase(ref int number)
        {
            number = number + 10;
        }
        public void GetFullName(out string fullName)
        {
            fullName = "Alzeena Tumkhewa";
        }
        public int SumAll(params int[] numbers)
        {
            int total = 0;

            foreach (int n in numbers)
            {
                total += n;
            }

            return total;
        }
    }
}
