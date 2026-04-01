using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System1.Models
{
    public class Room : Base
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public double RoomPrice { get; set; }
        public bool IsAvailable { get; set; }
        public Room(int RoomNumber, string RoomType, double RoomPrice)
        {
            this.RoomNumber = RoomNumber;
            this.RoomType = RoomType;
            this.RoomPrice = RoomPrice;
            this.IsAvailable = true;
        }
        public Room()
        {
        }
    }
}
