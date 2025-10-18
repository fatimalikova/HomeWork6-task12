using System;
using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine(Repeat("Ha!", 1));
        Console.WriteLine(Repeat("Ha!", 3));
        Console.WriteLine(Repeat("Ha!", 5));
    }

    public static string Repeat(string word, int count)
    {
        if (string.IsNullOrEmpty(word) || count <= 0)
        {
            return string.Empty;
        }

        var sb = new StringBuilder(count * word.Length);
        for (int i = 0; i < count; i++)
        {
            sb.Append(word);
        }

        return sb.ToString();
    }
}
