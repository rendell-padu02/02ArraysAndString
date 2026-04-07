using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    internal class LongestSequence
    {
        public static void Run()
        {
            Console.WriteLine("Enter array elements:");
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            int bestLength = 1;
            int bestStart = 0;

            int currentLength = 1;

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] == arr[i - 1])
                {
                    currentLength++;
                }
                else
                {
                    currentLength = 1;
                }

                if (currentLength > bestLength)
                {
                    bestLength = currentLength;
                    bestStart = i - currentLength + 1;
                }
            }

            // Print result
            for (int i = bestStart; i < bestStart + bestLength; i++)
            {
                Console.Write(arr[i] + " ");
            }
        }
    }
}
