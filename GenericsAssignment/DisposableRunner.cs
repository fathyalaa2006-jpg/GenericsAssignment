using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsAssignment
{
    public class DisposableRunner
    {
        public void DisposeAll<T>(IEnumerable<T> items) where T : IDisposable
        {
            foreach (var item in items)
                item.Dispose();
        }
    }
}
