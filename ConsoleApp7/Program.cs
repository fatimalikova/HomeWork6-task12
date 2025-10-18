
namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { -4, 2, -7, 0, 5 };

            int[] result = ConvertNegativesToPositives(numbers);

            for (int i = 0; i < result.Length; i++)
            {
                Console.Write(result[i] + " ");
            }

            Console.WriteLine();
        }

        public static int[] ConvertNegativesToPositives(int[] array)
        {
            if (array is null) throw new ArgumentNullException(nameof(array));

            for (int i = 0; i < array.Length; i++)
            {
                int v = array[i];
                if (v < 0)
                {
                    
                    array[i] = v == int.MinValue ? int.MaxValue : -v;
                }
            }

            return array;
        }
    }
}
