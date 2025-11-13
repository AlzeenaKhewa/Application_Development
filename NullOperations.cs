using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop3
{
        public class NullOperations
        {
            public void PerformNullChecks()
            {
                string username = null;
                Console.WriteLine($"username: {(username ?? "is null")}");

                string ternaryResult = (username == null) ? "Username is not available" : username;
                Console.WriteLine($"Ternary Operator result: {ternaryResult}");

                string nullCoalescingResult = username ?? "Username is not available";
                Console.WriteLine($"Null-Coalescing Operator result: {nullCoalescingResult}");

                username ??= "DefaultUser"; 
                Console.WriteLine($"Username after ??= (first assignment): {username}");

                username ??= "AnotherUser";
                Console.WriteLine($"Username after ??= (second assignment, not null): {username}");
            }
        }
    }

