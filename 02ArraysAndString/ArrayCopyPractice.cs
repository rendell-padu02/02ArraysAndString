using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    internal class ArrayCopyPractice
    {
        public static void Run()
        {
            int[] original = new int[10];
                        
            for (int i = 0; i < original.Length; i++)
            {
                original[i] = i + 1; 
            }

            int[] copy = new int[original.Length];


            for (int i = 0; i < original.Length; i++)
            {
                copy[i] = original[i];
            }


            Console.WriteLine("Original Array:");
            for (int i = 0; i < original.Length; i++)
            {
                Console.Write(original[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Copied Array:");
            for (int i = 0; i < copy.Length; i++)
            {
                Console.Write(copy[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
