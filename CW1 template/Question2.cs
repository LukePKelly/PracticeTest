using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CW1_template
{
    public class Question2
    {
        public static void question2()
        {
            // Question 2:
            Console.WriteLine("\n-------Question 2-------");
            // Enter code and comments here...

            // This program prints the numbers from 10 to 1 desceninding
            int number = 10; // Initialize number to 10
            while (number > 0)
            {
                Console.WriteLine(number); // Print the current number
                number--; // Decrement the number by 1
            }

        }
    }
}
