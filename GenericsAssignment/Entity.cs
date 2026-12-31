using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsAssignment
{
    public class Entity
    {
        public int Id { get; set; }

    }
    public class EntityPrinter<T> where T : Entity
    {
        public void PrintId(T entity) => Console.WriteLine(entity.Id);
    }
}