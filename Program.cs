using System;

namespace PalindromeChecker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Masukkan string:");
            string? input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Input kosong.");
                return;
            }

            bool isPalindrome = IsPalindrome(input);
            Console.WriteLine(isPalindrome);
        }

        static bool IsPalindrome(string text)
        {
            var cleaned = RemoveNonAlpha(text.ToLower());

            int left = 0;
            int right = cleaned.Length - 1;

            while (left < right)
            {
                if (cleaned[left] != cleaned[right])
                    return false;
                left++;
                right--;
            }

            return true;
        }

        static string RemoveNonAlpha(string text)
        {
            char[] arr = text.ToCharArray();
            arr = Array.FindAll(arr, c => char.IsLetterOrDigit(c));
            return new string(arr);
        }
    }
}