using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsAssignment
{
    public class Factory<T> where T : new()
    {
        public T Create() => new T();
    }
}
