using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    public class ReverseString
    {
        public static void Run()
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            Console.WriteLine("\n--- Method 1: Using char array ---");
            ReverseUsingArray(input);

            Console.WriteLine("\n--- Method 2: Using for loop ---");
            ReverseUsingLoop(input);
        }

        // Method 1: char array + reverse
        private static void ReverseUsingArray(string input)
        {
            char[] arr = input.ToCharArray();
            Array.Reverse(arr);
            string reversed = new string(arr);

            Console.WriteLine("Reversed: " + reversed);
        }

        // Method 2: loop from end
        private static void ReverseUsingLoop(string input)
        {
            Console.Write("Reversed: ");

            for (int i = input.Length - 1; i >= 0; i--)
            {
                Console.Write(input[i]);
            }

            Console.WriteLine();
        }
    }
}
