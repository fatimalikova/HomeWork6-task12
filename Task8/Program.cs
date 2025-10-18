using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(IsOnlyLetters("Salam"));     
        Console.WriteLine(IsOnlyLetters("455"));            
        Console.WriteLine(IsOnlyLetters("Fatimaaa7")); 
    }

    static bool IsOnlyLetters(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;

        foreach (char c in text)
        {
            if (!char.IsLetter(c))
                return false;
        }
        return true;
    }
}

