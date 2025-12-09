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
                Console.WriteLine("4. Mark room as Unavailable");
                Console.WriteLine("5. Exit"); 
                Console.Write("Select an option:"); 

                string choice = Console.ReadLine(); 

                switch (choice)
                {
                    case "1": 
                    ShowRoomStatus();
                    break; 
                    case "2":
                    CheckIn(); 
                    Console.ReadKey(); 
                    break;
                    case "3": 
                    CheckOut();
                    Console.ReadKey(); 
                    break; 
                    case "4": 
                    MarkUnavailable(); 
                    break; 
                    case "5":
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

            static void CheckIn()
            {
                Console.WriteLine("Check in guest"); 
                // frågar efter room number
                Console.Write("Enter Room Number: "); 
                string input = Console.ReadLine(); 
                int roomNum = int.Parse(input); 

                // Kollar om rummet finns i listan
                Room selectedRoom = null; 

                foreach (Room r in rooms)
                {
                    if (r.Roomnumber == roomNum)
                    {
                        selectedRoom = r; 
                        break; 
                    }
                }

                if (selectedRoom == null)
                {
                    Console.WriteLine("Room not found."); 
                }
                else if (selectedRoom.Status != RoomStatus.Available)
                {
                    Console.WriteLine("Room is not available"); 
                }
                else
                {
                    Console.Write("Enter Guest Name:"); 
                    string name = Console.ReadLine(); 

                    selectedRoom.GuestName = name; 
                    selectedRoom.Status = RoomStatus.Occupied;

                    fileHandler.SaveRooms(roomFilePath, rooms); 
                    Console.WriteLine("Check in successful!"); 
                }

                Console.WriteLine("Press any key to return to menu"); 
                Console.ReadKey(); 
            }

            static void CheckOut()
            {
                Console.WriteLine("Check out guest"); 

                Console.WriteLine("Enter Room Number: "); 
                string input = Console.ReadLine(); 
                int roomNum = int.Parse(input);

                Room selectedRoom = null; 

                foreach (Room r in rooms)
                {
                    if (r.Roomnumber == roomNum)
                    {
                        selectedRoom = r; 
                        break; 
                    }
                }
                if (selectedRoom == null)
                {
                    Console.WriteLine("Room not found"); 
                }
                else if (selectedRoom.Status != RoomStatus.Occupied)
                {
                    Console.WriteLine("Error: this room is not currently occupied");
                }
                else
                {
                    Console.WriteLine($"Checking out guest: {selectedRoom.GuestName}");

                    selectedRoom.GuestName = "None"; 
                    selectedRoom.Status = RoomStatus.Available; 

                    fileHandler.SaveRooms(roomFilePath, rooms); 

                    Console.WriteLine("Check out successful!");  
                }

                Console.WriteLine("Press any key to return to menu"); 
                Console.ReadKey();
            }

          static void MarkUnavailable()
            {
                Console.WriteLine("Mark room as unavailable"); 

                Console.Write("Enter Room Number: "); 
                string input = Console.ReadLine(); 
                int roomNum = int.Parse(input); 

                Room selectedRoom = null; 

                foreach (Room r in rooms)
                {
                    if (r.Roomnumber == roomNum)
                    {
                        selectedRoom = r; 
                        break; 
                    }
                }

                if (selectedRoom == null)
                {
                    Console.WriteLine("Room not found"); 
                }
                else if (selectedRoom.Status == RoomStatus.Occupied)
                {
                    Console.WriteLine($"Error: Room {selectedRoom.Roomnumber}  is currently occupied by {selectedRoom.GuestName}, cannot mark as unavailable"); 
                }
                else
                {
                    selectedRoom.Status = RoomStatus.Unavailable; 
                    fileHandler.SaveRooms(roomFilePath, rooms); 
                    Console.WriteLine($"Room {roomNum} is now marked as unavailable"); 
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