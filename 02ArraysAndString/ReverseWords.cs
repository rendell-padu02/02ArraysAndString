using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    internal class ReverseWords
    {
        public static void Run()
        {
            Console.Write("Enter a sentence: ");
            string input = Console.ReadLine();

            string result = ReverseSentence(input);

            Console.WriteLine("\nResult:");
            Console.WriteLine(result);
        }

        private static string ReverseSentence(string input)
        {
            List<string> words = new List<string>();
            StringBuilder currentWord = new StringBuilder();

            
            char[] separators = { ' ', '.', ',', ':', ';', '=', '(', ')', '&', '[', ']', '"', '\'', '\\', '/', '!', '?' };

            // Step 1: Extract words
            foreach (char c in input)
            {
                if (Array.IndexOf(separators, c) == -1)
                {
                    currentWord.Append(c);
                }
                else
                {
                    if (currentWord.Length > 0)
                    {
                        words.Add(currentWord.ToString());
                        currentWord.Clear();
                    }
                }
            }

            // Add last word if exists
            if (currentWord.Length > 0)
                words.Add(currentWord.ToString());

            // Step 2: Reverse words list
            words.Reverse();

            // Step 3: Rebuild sentence
            StringBuilder result = new StringBuilder();
            int wordIndex = 0;
            currentWord.Clear();

            foreach (char c in input)
            {
                if (Array.IndexOf(separators, c) == -1)
                {
                    currentWord.Append(c);
                }
                else
                {
                    if (currentWord.Length > 0)
                    {
                        result.Append(words[wordIndex++]);
                        currentWord.Clear();
                    }
                    result.Append(c); 
                }
            }

            // Add last word if exists
            if (currentWord.Length > 0)
            {
                result.Append(words[wordIndex]);
            }

            return result.ToString();
        }
    }
}
