using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop4
{
    public class Student
    {
        // instance fields
            public string Name = ""; 
            public int Age;
            public string Program = ""; 

        // static field 
            public static string college = "Itahari International College";

            public void DisplayInfo()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Program: " + Program);
        }
    }
}
