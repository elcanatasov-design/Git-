using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    public class MyList<T>
    {
        private T[] _item;
        private int _count;
        public MyList() 
        {
            _item = new T[4];
            _count = 0;
        }
        public void Add(T item) 
        {
            if (_count == _item.Length)
            {
                T[] newArray = new T[_item.Length * 2];
                Array.Copy(_item, newArray, _count);
                _item = newArray;
            }
            _item[_count] = item;
            ++_count;
        }
        public void Clear() 
        {
            _item = new T[4];
            _count = 0;
        }
        public void AddRange(T[] items) 
        {
            foreach (T item in items) 
            {
                Add(item);
            }
        } 
        public void Find(T x) 
        {
            if (_item.Contains(x))
            {
                Console.WriteLine("Array daxilinde movcuddur");
            }
            else { Console.WriteLine("Movcud deyil"); }
                    
        }
        public int  Count => _count;
    }
}

