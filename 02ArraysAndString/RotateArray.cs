using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    internal class RotateArray
    {
        public static void Run()
        {
            // Input array
            Console.WriteLine("Enter array elements:");
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            int n = arr.Length;

            Console.Write("Enter number of rotations: ");
            int k = int.Parse(Console.ReadLine());

            int[] sum = new int[n];

            // For each rotation
            for (int r = 1; r <= k; r++)
            {
                int[] rotated = new int[n];

                // Rotate array
                for (int i = 0; i < n; i++)
                {
                    int newIndex = (i + r) % n;
                    rotated[newIndex] = arr[i];
                }

                // Add to sum array
                for (int i = 0; i < n; i++)
                {
                    sum[i] += rotated[i];
                }
            }

            // Print result
            Console.WriteLine("Result:");
            Console.WriteLine(string.Join(" ", sum));
        }
    }
}
