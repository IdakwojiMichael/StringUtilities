using System;
using System.Linq;

namespace StringUtilities
{
    public static class StringUtils
    {
        public static bool IsPalindrome(string input)
        {
            if (input == null)
                return false;

            var reversed = new string(input.Reverse().ToArray());
            return input == reversed;
        }

        public static string Reverse(string input)
        {
            if (input == null)
                return null;

            return new string(input.Reverse().ToArray());
        }

        public static int CountVowels(string input)
        {
            if (string.IsNullOrEmpty(input))
                return 0;

            var vowels = "aeiouAEIOU";
            return input.Count(c => vowels.Contains(c));
        }
    }
}
