using Hotel_Management_System1.IRepository;
using Hotel_Management_System1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System1.GenericImplement
{
    public class GenericHMS<T> : IRepository<T> where T : Base
    {
        private List<T> _data = new List<T>();
        public GenericHMS()
        {
            _data = new List<T>();
        }

        public IEnumerable<T> GetAll()
        {
            return this._data.ToList();
        }

        public T GetById(int id)
        {
            return this._data.FirstOrDefault(s => s.ID == id);
        }

        public void AddRange(IEnumerable<T> range)
        {
            foreach (var entity in range)
            {
                this._data.Add(entity);
            }
        }

        public void Add(T Item)
        {
            this._data.Add(Item);
        }

        public void Delete(int ID)
        {
            var entity = this._data.FirstOrDefault(x => x.ID == ID);
            if (entity != null)
            {
                this._data.Remove(entity);
            }
        }


        public void Update(T Item)
        {
            var upd = this._data.FirstOrDefault(x => x.ID == Item.ID);

            if (upd != null)
            {
                int index = this._data.IndexOf(upd);
                this._data[index] = Item;
            }
            else
            {
                Console.WriteLine("Item not found to update!");
            }
        }

    }
}
