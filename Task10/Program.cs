using System;

namespace Task10
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Account.Login("lorem123", "123456*"); 
            Account.Login("wrong", "password");  
        }
    }

    public class Account
    {
        public static void Login(string username, string password)
        {
            const string expectedUser = "lorem123";
            const string expectedPass = "123456*";

            if (username == expectedUser && password == expectedPass)
            {
                Console.WriteLine("Giriş uğurludur");
            }
            else
            {
                Console.WriteLine("Email və ya password səhvdir");
            }
        }
    }
}
