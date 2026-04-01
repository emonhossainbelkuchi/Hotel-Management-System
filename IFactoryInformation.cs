using Hotel_Management_System1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System1.IRepository
{
    public interface IFactoryInformation
    {
        IRepository<T> createRepo<T>() where T : Base;
    }
}
