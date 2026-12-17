/*
Q1: A generic class is a class that uses a type parameter. Generics allow reusable code and provide type safety.

Q3: Multiple type parameters means that a generic type can use more than one type parameter. Pair<TKey, TValue> uses one type for the key and another for the value.

Q4: A generic method is a method that has its own type parameter. It can work with different data types without writing a separate method for each type.

Q6: A generic interface is an interface that uses a type parameter. It defines operations that can work with different data types, such as IRepository<T>.

Q7: The struct constraint restricts the type parameter to value types.

Q8: The class constraint restricts the type parameter to reference types.

Q9: The new() constraint requires the type argument to have a public parameterless constructor. It allows creating an object using new T().

Q10: The interface constraint requires the type argument to implement a specific interface.

Q11: The base class constraint requires the type argument to inherit from a specific base class.

Q12: Multiple constraints can be applied to one type parameter using where. For example: where T : BaseEntity, IAuditable, new().

Q13: The default keyword returns the default value of a type. For example, default(int) is 0 and default(string) is null.

Q15: Covariance uses the out keyword. It allows a generic type to use a more derived type where a less derived type is expected. The type parameter is used as an output type.

Q16: Contravariance uses the in keyword. It allows a generic type to use a less derived type where a more derived type is expected. The type parameter is used as an input type.

Q17: Covariance uses out and is used for output values. Contravariance uses in and is used for input values.

Q18: Static members in a generic class belong to a specific constructed type. For example, GenericCounter<int> and GenericCounter<string> have separate static fields.

Q19: A class can inherit from a generic class by specifying the type argument. A derived generic class can also pass its type parameter to the base generic class.
*/

using System;
using System.Collections.Generic;

public class Container<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }
}

public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

public interface IRepository<T>
{
    void Add(T item);
    T Get(int id);
    List<T> GetAll();
}

public interface IPrintable
{
    void Print();
}

public class Document : IPrintable
{
    public void Print()
    {
        Console.WriteLine("Document printed");
    }
}

public class Person
{
    public string Name { get; set; }

    public Person()
    {
        Name = "";
    }
}

public class Employee : Person
{
}

public class Factory<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}

public class StructBox<T> where T : struct
{
    public T Value { get; set; }

    public StructBox(T value)
    {
        Value = value;
    }
}

public class ClassRepository<T> where T : class
{
    public T Item { get; set; }

    public ClassRepository(T item)
    {
        Item = item;
    }
}

public class Printer<T> where T : IPrintable
{
    public void PrintItem(T item)
    {
        item.Print();
    }
}

public class PersonRepository<T> where T : Person
{
    public T Item { get; set; }

    public PersonRepository(T item)
    {
        Item = item;
    }
}

public interface IAuditable
{
    void Audit();
}

public class BaseEntity
{
    public int Id { get; set; }
}

public class Order : BaseEntity, IAuditable
{
    public Order()
    {
        Id = 1;
    }

    public void Audit()
    {
        Console.WriteLine("Order audited");
    }
}

public class MultipleConstraintRepository<T>
    where T : BaseEntity, IAuditable, new()
{
    public T Create()
    {
        return new T();
    }
}

public class SafeList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        if (index < 0 || index >= items.Count)
        {
            return default(T);
        }

        return items[index];
    }
}

public interface IProducer<out T>
{
    T Get();
}

public class Animal
{
    public string Name { get; set; }
}

public class Dog : Animal
{
}

public class DogProducer : IProducer<Dog>
{
    public Dog Get()
    {
        return new Dog { Name = "Buddy" };
    }
}

public interface IProcessor<in T>
{
    void Process(T item);
}

public class AnimalProcessor : IProcessor<Animal>
{
    public void Process(Animal item)
    {
        Console.WriteLine("Processing animal: " + item.Name);
    }
}

public class GenericCounter<T>
{
    public static int Count = 0;
}

public class Base<T>
{
    public T Value { get; set; }

    public Base(T value)
    {
        Value = value;
    }

    public void Show()
    {
        Console.WriteLine("Base Value: " + Value);
    }
}

public class Derived<T> : Base<T>
{
    public Derived(T value) : base(value)
    {
    }

    public void ShowDerived()
    {
        Console.WriteLine("Derived Value: " + Value);
    }
}

public class Cache<TKey, TValue> where TKey : notnull
{
    private class CacheItem
    {
        public TValue Value { get; set; }
        public DateTime ExpirationTime { get; set; }
    }

    private Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

    public void Add(TKey key, TValue value, TimeSpan expiration)
    {
        items[key] = new CacheItem
        {
            Value = value,
            ExpirationTime = DateTime.Now.Add(expiration)
        };
    }

    public TValue Get(TKey key)
    {
        if (!items.ContainsKey(key))
        {
            return default(TValue);
        }

        if (DateTime.Now >= items[key].ExpirationTime)
        {
            items.Remove(key);
            return default(TValue);
        }

        return items[key].Value;
    }

    public void Remove(TKey key)
    {
        items.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!items.ContainsKey(key))
        {
            return false;
        }

        if (DateTime.Now >= items[key].ExpirationTime)
        {
            items.Remove(key);
            return false;
        }

        return true;
    }
}

public class Program
{
    public static void Swap<T>(ref T first, ref T second)
    {
        T temp = first;
        first = second;
        second = temp;
    }

    public static T FindMax<T>(T first, T second) where T : IComparable<T>
    {
        if (first.CompareTo(second) > 0)
        {
            return first;
        }

        return second;
    }

    public static void Main()
    {
        Console.WriteLine("Q1: A generic class is a class that uses a type parameter. Generics allow code reusability, type safety and better performance.");

        Container<int> container = new Container<int>();
        container.Add(10);
        Console.WriteLine("Q2: " + container.Get(0));

        Pair<int, string> pair = new Pair<int, string>(1, "One");
        Console.WriteLine("Q3: " + pair.Key + " - " + pair.Value);

        int first = 10;
        int second = 20;
        Swap(ref first, ref second);
        Console.WriteLine("Q4: " + first + " - " + second);

        Console.WriteLine("Q5: " + FindMax(10, 20));

        Console.WriteLine("Q6: IRepository<T> is a generic interface that defines Add, Get and GetAll methods.");

        StructBox<int> structBox = new StructBox<int>(100);
        Console.WriteLine("Q7: " + structBox.Value);

        ClassRepository<Person> classRepository = new ClassRepository<Person>(new Person { Name = "Ali" });
        Console.WriteLine("Q8: " + classRepository.Item.Name);

        Factory<Person> factory = new Factory<Person>();
        Console.WriteLine("Q9: " + factory.Create().Name);

        Printer<Document> printer = new Printer<Document>();
        Console.Write("Q10: ");
        printer.PrintItem(new Document());

        PersonRepository<Employee> personRepository = new PersonRepository<Employee>(new Employee { Name = "Omar" });
        Console.WriteLine("Q11: " + personRepository.Item.Name);

        MultipleConstraintRepository<Order> orderRepository = new MultipleConstraintRepository<Order>();
        Order order = orderRepository.Create();
        Console.WriteLine("Q12: " + order.Id);

        int defaultNumber = default(int);
        string defaultText = default(string);
        Console.WriteLine("Q13: default(int) = " + defaultNumber);
        Console.WriteLine("Q13: default(string) = " + (defaultText == null ? "null" : defaultText));

        SafeList<string> safeList = new SafeList<string>();
        safeList.Add("Hello");
        Console.WriteLine("Q14: " + safeList.Get(0));
        Console.WriteLine("Q14 invalid index: " + (safeList.Get(5) == null ? "default" : safeList.Get(5)));

        IProducer<Dog> dogProducer = new DogProducer();
        IProducer<Animal> animalProducer = dogProducer;
        Console.WriteLine("Q15: Covariance uses out and allows a producer of a derived type to be assigned to a producer of its base type.");
        Console.WriteLine(animalProducer.Get().Name);

        IProcessor<Animal> animalProcessor = new AnimalProcessor();
        IProcessor<Dog> dogProcessor = animalProcessor;
        Console.WriteLine("Q16: Contravariance uses in and allows a processor of a base type to be assigned to a processor of its derived type.");
        dogProcessor.Process(new Dog { Name = "Buddy" });

        Console.WriteLine("Q17: Covariance uses out for output types. Contravariance uses in for input types.");

        GenericCounter<int>.Count++;
        GenericCounter<int>.Count++;
        GenericCounter<string>.Count++;
        Console.WriteLine("Q18: int count = " + GenericCounter<int>.Count);
        Console.WriteLine("Q18: string count = " + GenericCounter<string>.Count);

        Derived<int> derived = new Derived<int>(10);
        Console.WriteLine("Q19:");
        derived.Show();
        derived.ShowDerived();

        Cache<string, string> cache = new Cache<string, string>();
        cache.Add("name", "Ali", TimeSpan.FromSeconds(60));
        Console.WriteLine("Q20 Get: " + cache.Get("name"));
        Console.WriteLine("Q20 Contains: " + cache.Contains("name"));
        cache.Remove("name");
        Console.WriteLine("Q20 Contains after Remove: " + cache.Contains("name"));
    }
}
