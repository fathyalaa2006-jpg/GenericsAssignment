using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsAssignment
{
    public class ReferenceHolder<T> where T : class
    {
        public T? Value { get; set; }
    }
}
