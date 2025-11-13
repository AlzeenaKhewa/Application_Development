using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop3
{
    public class ExceptionHandler
    {
        public void InputException()
        {
            Console.Write("Enter a number to convert to an integer: ");
            string input = Console.ReadLine();

            try
            {
                int number = int.Parse(input);
                Console.WriteLine($"Successfully converted '{input}' to integer: {number}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            catch (OverflowException)
            {
                Console.WriteLine("The number entered is too large or too small for an integer.");
            }
            finally
            {
                Console.WriteLine("Program Executed (Number Input)");
            }
        }
        public void ValidatePassword()
        {
            Console.Write("Enter a password: ");
            string password = Console.ReadLine();

            try
            {
                if (password.Length < 6)
                {
                    throw new ArgumentException("Password must be at least 6 characters.");
                }
                Console.WriteLine("Password satisfied the requirement.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Program Executed (Password Validation)");
            }
        }
    }
}