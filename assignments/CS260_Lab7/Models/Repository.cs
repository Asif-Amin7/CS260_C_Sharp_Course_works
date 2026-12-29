using System.Collections.Generic;

namespace LibraryBookApp.Models
{
    // T allows this repository to store any specified type.
    public class Repository<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public void Remove(T item)
        {
            items.Remove(item);
        }

        public List<T> GetAll()
        {
            // Return a copy so callers cannot change the stored list directly.
            return new List<T>(items);
        }

        public void Clear()
        {
            items.Clear();
        }
    }
}
