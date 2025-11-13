using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C___Advanced_01
{
    public class FixedSizeList<T>: List<T>
    {
        public int capacity { get;  set; }
        public List <T> items { get; set; }

        public FixedSizeList (int capacity)
        {
           this. capacity = capacity;
            items = new List<T>( capacity);

        }
        public void Add(T item)
        {
            if (items.Count >= capacity)
            {
                throw new Exception("List is full");
            }

            items.Add(item);
        }



        public T Get(int index)
        {
           if (index < 0 || index >= items.Count)
           {
                throw new Exception("Index is out of range");
           }
            return items[index];
        }

        public IEnumerator<T> GetEnumerator()
        {
            return items.GetEnumerator();
        }


    }


}
