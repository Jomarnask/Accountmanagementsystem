using System;

namespace Accountmanagementsystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ACCOUNT MANAGEMENT SYSTEM");
        string username = "jomar123";
        string password = "pogi123";

        Console.WriteLine("Enter Username here: ");
            string usernameInput = Console.ReadLine();
        Console.WriteLine("Enter Password here: ");
            string passwordInput = Console.ReadLine();

        if (usernameInput == username && passwordInput == password)
        { 
        Console.WriteLine("Login Succesful!");
        }
        else
        {
        Console.WriteLine("Incorrect credials.");
        }
    
       }

    }
}
