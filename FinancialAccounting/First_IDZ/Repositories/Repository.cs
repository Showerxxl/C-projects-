using System;
using System.Collections.Generic;
using System.Linq;

namespace FinanceApp.Repositories
{
    public class Repository<T>
    {
        private Dictionary<Guid, T> data = new Dictionary<Guid, T>();

        public void Add(Guid id, T item)
        {
            data[id] = item;
        }

        public T Get(Guid id)
        {
            data.TryGetValue(id, out T item);
            return item;
        }

        public void Update(Guid id, T item)
        {
            if (data.ContainsKey(id))
                data[id] = item;
            else
                throw new Exception("Объект не найден");
        }

        public void Delete(Guid id)
        {
            if (data.ContainsKey(id))
                data.Remove(id);
            else
                throw new Exception("Объект не найден");
        }

        public List<T> ListAll() => data.Values.ToList();
    }
}