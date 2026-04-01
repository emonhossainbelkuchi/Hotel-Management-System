using Hotel_Management_System1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System1.IRepository
{
    public interface IRepository<T> where T : Base
    {
        T GetById(int id);
        IEnumerable<T> GetAll();
        void AddRange(IEnumerable<T> range);

        void Add(T Item);
        void Delete(int ID);
        void Update(T Item);
    }

}
