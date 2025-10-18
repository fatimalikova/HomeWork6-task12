namespace Task_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(DuzgunYazi("saLAm nEceSen"));
        }
        public static string DuzgunYazi(string metn)
        {
            if (string.IsNullOrWhiteSpace(metn))
                return metn;

            metn = metn.ToLower(); 
            return char.ToUpper(metn[0]) + metn.Substring(1); 
        }

    }
}
