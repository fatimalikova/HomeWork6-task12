using System;

class Program
{
    static void Main()
    {
        string text = "Salam Men Fatima";

        string[] words = SplitBySpaces(text);

        foreach (string word in words)
        {
            Console.WriteLine(word);
        }
    }

    static string[] SplitBySpaces(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return new string[0]; 
        }

        return text.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries); //yeni funksiya!
    }
}

