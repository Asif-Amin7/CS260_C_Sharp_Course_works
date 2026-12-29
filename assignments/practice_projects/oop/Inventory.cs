using System;

public class Inventory<T> where T : IComparable<T>
{
    private T[] items {get;}
    public int count {get; private set;}
    public Inventory(int capacity, T defaultValue)
    {
        items = new T[capacity];
        for (int i = 0; i < capacity; i++)
        {
            items[i] = defaultValue;
        }
        count = 0;
    }

    public void AddItem(T item)
    {
        if (count < items.Length)
        {
            items[count] = item;
            count++;
        }
        else
        {
            Console.WriteLine("Inventory is full. Cannot add more items.");
        }
    }
    public T getItem(int index)
    {
        if (index >= 0 && index < count)
        {
            return items[index];
        }
        else
        {
            throw new IndexOutOfRangeException("Index is out of range.");
        }
    }
    public void SortInventory()
    {
        Array.Sort(items, 0, count);
    }


}