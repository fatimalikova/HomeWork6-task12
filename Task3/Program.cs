using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine(IsPalindrome("Fatima"));   
        Console.WriteLine(IsPalindrome("Malikova"));    
        Console.WriteLine(IsPalindrome("PA401"));
        Console.WriteLine(IsPalindrome("AnnA"));
    }

    public static bool IsPalindrome(string word)
    {
        if (word == null)
        {
            return false;
        }

        string s = word.ToLowerInvariant(); 

        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            if (s[left] != s[right])
            {
                return false;
            }
            left++;
            right--;
        }

        return true;
    }
}
