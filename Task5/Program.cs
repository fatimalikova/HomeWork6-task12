using System;
using System.Text;

namespace Task5
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string input = "Salam";
            Console.WriteLine(ReverseString(input)); 
        }

        public static string ReverseString(string str)
        {
            if (str == null)
            {
                return string.Empty;
            }

            var sb = new StringBuilder(str.Length);
            for (int i = str.Length - 1; i >= 0; i--)
            {
                sb.Append(str[i]);
            }

            return sb.ToString();
        }
    }
}
