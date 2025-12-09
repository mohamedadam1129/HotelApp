using System; 
using System.IO; 

namespace HotelApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool success = AttemptLogin(); 

            if (success == true)
            {
                Console.WriteLine("Login successful!"); 
            }
        }

        static bool AttemptLogin()
        {
            while (true)
            {
                Console.WriteLine("Login"); 
                
                Console.Write("Username:"); 
                string username = Console.ReadLine(); 

                Console.Write("Password"); 
                string password = Console.ReadLine(); 

                // Kallar på helper metod för att kolla inloggnings
                bool isVaild = CheckCredentials(username, password); 

                if (isVaild == true)
                {
                    return true; 
                }
                else
                {
                    Console.WriteLine("Wrong credentials. Try again"); 
                }
            }
        }

        static bool CheckCredentials(string inputUser, string inputPass)
        {
            string[] lines = File.ReadAllLines("users.txt"); 

            // kollar varje line 
            foreach (string line in lines)
            {
                string[] parts = line.Split(','); 

                if (parts[0] == inputUser && parts[1] == inputPass)
                {
                    return true; 
                }
            }

            return false; 
        }
    }
}