using System;
using System.Collections.Generic;
using GenericsAssignment;

internal class Program
{
    static void Main(string[] args)
    {
        var container = new Container<int>();
        container.Add(10);
        container.Add(20);
        Console.WriteLine(container.Get(0));

        var pair = new Pair<int, string>(1, "Item");
        Console.WriteLine($"{pair.Key}: {pair.Value}");

        int a = 5, b = 10;
        Swap(ref a, ref b);
        Console.WriteLine($"{a}, {b}");

        int max = FindMax(3, 9, 2, 7);
        Console.WriteLine(max);

        var numberBox = new NumberBox<int> { Value = 42 };
        Console.WriteLine(numberBox.Value);

        var refHolder = new ReferenceHolder<string> { Value = "Hello" };
        Console.WriteLine(refHolder.Value);

        var factory = new Factory<Entity>();
        var createdEntity = factory.Create();
        createdEntity.Id = 77;
        Console.WriteLine(createdEntity.Id);

        var disposableRunner = new DisposableRunner();
        disposableRunner.DisposeAll(new List<IDisposable>());

        var printer = new EntityPrinter<Entity>();
        printer.PrintId(createdEntity);

        var repo = new Repository<MemoryStream>();
        using var stream = repo.Create();
        Console.WriteLine(stream.Length);

        var safeList = new SafeList<string>();
        safeList.Add("First");
        Console.WriteLine(safeList.Get(0));
        Console.WriteLine(safeList.Get(99));

        var intContainer = new IntContainer();
        intContainer.Add(100);
        Console.WriteLine(intContainer.Get(0));

        var namedContainer = new NamedContainer<string>();
        namedContainer.Add("Named");
        Console.WriteLine(namedContainer.Get(0));

        var cache = new Cache<string, int>();
        cache.Add("score", 95, TimeSpan.FromSeconds(10));
        Console.WriteLine(cache.Contains("score"));
        Console.WriteLine(cache.Get("score"));
        cache.Remove("score");
        Console.WriteLine(cache.Contains("score"));
    }

    static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    static T FindMax<T>(params T[] values) where T : IComparable<T>
    {
        if (values == null || values.Length == 0)
            throw new ArgumentException("No values");

        T max = values[0];
        foreach (T v in values)
            if (v.CompareTo(max) > 0) max = v;
        return max;
    }
}
