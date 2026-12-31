using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsAssignment
{
    public class Repository<T> where T : class, IDisposable, new()
    {
        public T Create() => new T();
    }
}
