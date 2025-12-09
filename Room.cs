namespace HotelApp
{
    internal class Room
    {
       internal int Roomnumber;
       internal string GuestName; 

       internal RoomStatus Status; 

       internal Room(int roomNumber, string guestName, RoomStatus status)
        {
            Roomnumber = roomNumber; 
            GuestName = guestName; 
            Status = status; 
        }

        internal string GetDataForFile()
        {
            return Roomnumber + "," + Status + "," + GuestName; 
        }
    }
}