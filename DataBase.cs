using Hotel_Management_System1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System1.Database
{
    public static class DataBase
    {
        public static List<Room> rooms = new List<Room>();
        public static List<Customer> customers = new List<Customer>();
        public static List<Booking> bookings = new List<Booking>();
    }
}
