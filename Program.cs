using System; 
using System.IO;
using System.Runtime.CompilerServices;

namespace HotelApp
{
    internal class Program
    {
       static Room[] rooms; 
       static FileHandler fileHandler = new FileHandler(); 
       static string roomFilePath = "rooms.txt";

        static void Main(string[] args)
        {  
            //1. Login
            if (AttemptLogin() == true)
            {
                Console.WriteLine("Login succesful!"); 
            }
            //2. Laddar room direkt
            rooms = fileHandler.LoadRooms(roomFilePath); 

            //3. Startar Main menu
            RunMenu(); 
        }

        static void RunMenu()
        {
            while (true)
            {
                Console.Clear(); 
                Console.WriteLine("Hotel Menu"); 
                Console.WriteLine("1. Show Room Status"); 
                Console.WriteLine("2. Check In Guest");
                Console.WriteLine("3. Check Out Guest"); 
                Console.WriteLine("4. Exit"); 
                Console.Write("Select an option:"); 

                string choice = Console.ReadLine(); 

                switch (choice)
                {
                    case "1": 
                    ShowRoomStatus();
                    break; 
                    case "2":
                    Console.WriteLine("Check in");
                    Console.ReadKey(); 
                    break;
                    case "3": 
                    Console.WriteLine("Check out"); 
                    Console.ReadKey(); 
                    break; 
                    case "4": 
                    return; 
                    default:
                    Console.WriteLine("Invalid choice. Try again"); 
                    Console.ReadKey(); 
                    break; 
                }
            }

            static void ShowRoomStatus()
            {
                Console.WriteLine("Room status"); 

                foreach (Room room in rooms)
                {
                    Console.Write(room.Roomnumber + "-" + room.Status); 

                    if (room.Status == RoomStatus.Occupied)
                    {
                        Console.Write("(" + room.GuestName + ")"); 
                    }

                    Console.WriteLine();
                }
                Console.WriteLine("Press any key to return to menu");
                Console.ReadKey(); 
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