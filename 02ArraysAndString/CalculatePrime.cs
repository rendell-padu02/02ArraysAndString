using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    internal class CalculatePrime
    {
        public static int[] FindPrimesInRange(int startNum, int endNum)
        {
            List<int> primes = new List<int>();

            for (int num = startNum; num <= endNum; num++)
            {
                if (num < 2) continue;

                bool isPrime = true;

                for (int i = 2; i <= Math.Sqrt(num); i++)
                {
                    if (num % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }

                if (isPrime)
                {
                    primes.Add(num);
                }
            }

            return primes.ToArray();
        }

        public static void Run()
        {
            Console.Write("I want Prime Number between: Start: ");
            int start = int.Parse(Console.ReadLine());
            Console.Write("and End: ");
            int end = int.Parse(Console.ReadLine());

            int[] result = FindPrimesInRange(start, end);

            Console.WriteLine($"Primes between {start} and {end}:");

            foreach (int num in result)
            {
                Console.Write(num + " ");
            }
        }
    }
}
