using _02ArraysAndString;
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose an option:");
        Console.WriteLine("1 - Array Copy Practice");
        Console.WriteLine("2 - List");
        Console.WriteLine("3 - Calculate Prime");
        Console.WriteLine("4 - Rotate Array");
        Console.WriteLine("5 - Finding Longest Sequence");
        Console.WriteLine("6 - Most Frequent Number");
        Console.WriteLine("7 - Reverse String");
        Console.WriteLine("8 - Reverse Words in Sentence");
        Console.WriteLine("9 - Extract Palindromes");
        Console.WriteLine("10 - Parse URL");
        Console.Write("Choose your option => ");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                ArrayCopyPractice.Run();
                break;

            case 2:
                ManageList.Run();
                break;

            case 3:
                CalculatePrime.Run();
                break;

            case 4:
                RotateArray.Run();
                break;
            case 5:
                LongestSequence.Run();
                break;

            case 6:
                MostFrequentNumber.Run();
                break;

            case 7:
                ReverseString.Run();
                break;

            case 8:
                ReverseWords.Run();
                break;

            case 9:
                FindPalindrome.Run();
                break;

            case 10:
                ParseURL.Run();
                break;

            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }
}