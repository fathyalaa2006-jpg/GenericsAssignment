using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsAssignment
{
    public class NumberBox<T> where T : struct
    {
        public T Value { get; set; }
    }
}
