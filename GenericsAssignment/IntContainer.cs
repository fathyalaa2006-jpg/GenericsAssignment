using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsAssignment
{
    public class IntContainer : Container<int>
    {
    }

    public class NamedContainer<T> : Container<T>
    {
    }
}
