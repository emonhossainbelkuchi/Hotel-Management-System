using Hotel_Management_System1.IRepository;
using Hotel_Management_System1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System1.GenericImplement
{
    public class HotelFactory : IFactoryInformation
    {
        public IRepository<T> createRepo<T>() where T : Base
        {
            return new GenericHMS<T>();
        }
    }
}
