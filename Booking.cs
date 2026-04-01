using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System1.Models
{
    public class Booking : Base
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public DateTime datetime { get; set; }
        public bool IsAvailable { get; set; }

        public Booking(int RoomNumber, string RoomType, bool IsAvailable)
        {
            this.RoomNumber = RoomNumber;
            this.RoomType = RoomType;
            datetime = DateTime.Now;
            this.IsAvailable = IsAvailable;
        }

        public Booking()
        {
        }
    }
}
