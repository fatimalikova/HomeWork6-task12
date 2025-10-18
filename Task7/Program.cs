using System;

class Program
{
    static void Main()
    {
        string text = "Salam dünya";


        for (int i = 0; i < 4 && i < text.Length; i++)
        {
            Console.Write(text[i]);
        }
        Console.WriteLine();
    }
}

