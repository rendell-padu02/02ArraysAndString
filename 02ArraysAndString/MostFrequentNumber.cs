using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    internal class MostFrequentNumber
    {
        public static void Run()
        {
            Console.WriteLine("Enter numbers:");
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            Dictionary<int, int> freq = new Dictionary<int, int>();

            // Step 1: Count frequency
            foreach (int num in arr)
            {
                if (!freq.ContainsKey(num))
                    freq[num] = 0;

                freq[num]++;
            }

            // Step 2: Find most frequent (leftmost)
            int maxCount = 0;
            int result = arr[0];

            foreach (int num in arr)
            {
                if (freq[num] > maxCount)
                {
                    maxCount = freq[num];
                    result = num;
                }
            }

            Console.WriteLine($"The number {result} is the most frequent (occurs {maxCount} times)");
        }
    }
}
