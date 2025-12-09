using System; 
using System.IO; 

namespace HotelApp
{
    internal class FileHandler
    {
        internal Room[] LoadRooms(string filePath)
        {
            string[] linesFromFile = File.ReadAllLines(filePath);

            Room[] roomList = new Room[linesFromFile.Length]; 

            for (int i = 0; i < linesFromFile.Length; i++)
            {
                string currentLine = linesFromFile[i]; 

                string[] roomDetails = currentLine.Split(','); 

                int roomNumber = int.Parse(roomDetails[0]); 

                string statusText = roomDetails[1]; 
                RoomStatus status = RoomStatus.Available; 

                if (statusText == "Occupied")
                {
                    status = RoomStatus.Occupied; 
                }
                else if (statusText == "Unavailable")
                {
                    status = RoomStatus.Unavailable; 
                }
                    string guestName = roomDetails[2]; 

                    roomList[i] = new Room(roomNumber, guestName, status); 
            }

            return roomList; 
            
        }

        internal void SaveRooms(string filePath, Room[] roomsToSave)
        {
            string[] linesToWrite = new string[roomsToSave.Length]; 

            for (int i = 0; i < roomsToSave.Length; i++)
            {
                linesToWrite[i] = roomsToSave[i].GetDataForFile(); 
            }

            File.WriteAllLines(filePath, linesToWrite); 
        }
    }
}