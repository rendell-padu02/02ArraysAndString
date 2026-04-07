using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    internal class FindPalindrome
    {
        public static void Run()
        {
            Console.Write("Enter text: ");
            string input = Console.ReadLine();

            List<string> result = GetPalindromes(input);

            Console.WriteLine("\nPalindromes:");
            Console.WriteLine(string.Join(", ", result));
        }

        private static List<string> GetPalindromes(string input)
        {
            char[] separators = { ' ', '.', ',', ':', ';', '!', '?', '(', ')', '[', ']', '"', '\'', '/', '\\' };

            string[] words = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            // Use HashSet for uniqueness
            HashSet<string> unique = new HashSet<string>();

            foreach (string word in words)
            {
                if (IsPalindrome(word))
                {
                    unique.Add(word);
                }
            }

            // Convert to list and sort
            List<string> result = new List<string>(unique);
            result.Sort(StringComparer.OrdinalIgnoreCase);

            return result;
        }

        private static bool IsPalindrome(string word)
        {
            int left = 0;
            int right = word.Length - 1;

            while (left < right)
            {
                if (char.ToLower(word[left]) != char.ToLower(word[right]))
                    return false;

                left++;
                right--;
            }

            return true;
        }
    }
}
