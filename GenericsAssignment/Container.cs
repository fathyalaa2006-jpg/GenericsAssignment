using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsAssignment
{
    public class Container <T>
    {
        private readonly List<T> items = new List<T>();
        public void Add(T item) => items.Add(item);
        public T Get(int index) => items[index];
    }
}
