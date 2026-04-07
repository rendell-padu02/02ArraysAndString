using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    internal class ManageList
    {
        public static void Run()
        {
            List<string> items = new List<string>();

            while (true)
            {
                Console.WriteLine("\nEnter command (+ item, - item, or -- to clear):");
                string input = Console.ReadLine();

                if (input.StartsWith("+ "))
                {
                    string item = input.Substring(2);
                    items.Add(item);
                }

                if (input.StartsWith("- ") && input != "--")
                {
                    string item = input.Substring(2);
                    items.Remove(item);
                }

                if (input == "--")
                {
                    items.Clear();
                }

                // Display current list
                Console.WriteLine("\nCurrent List:");
                if (items.Count == 0)
                {
                    Console.WriteLine("(empty)");
                }
                else
                {
                    foreach (var item in items)
                    {
                        Console.WriteLine("- " + item);
                    }
                }
            }
        }
    }
}
