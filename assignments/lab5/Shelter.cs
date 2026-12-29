using System;

public class Shelter<T> where T : Animal, IComparable<T>
{
    private T[] array;

    public int Count { get; private set; }

    public Shelter()
    {
        array = new T[0];
        Count = 0;
    }

    public void Add(T item)
    {
        T[] newArray = new T[Count + 1];

        for (int i = 0; i < Count; i++)
        {
            newArray[i] = array[i];
        }

        newArray[Count] = item;
        array = newArray;
        Count++;
    }

    public T GetItem(int index)
    {
        return array[index];
    }

    public T Max()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("The shelter is empty.");
        }

        T largest = array[0];

        for (int i = 1; i < Count; i++)
        {
            if (array[i].CompareTo(largest) > 0)
            {
                largest = array[i];
            }
        }

        return largest;
    }

    public T Min()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("The shelter is empty.");
        }

        T smallest = array[0];

        for (int i = 1; i < Count; i++)
        {
            if (array[i].CompareTo(smallest) < 0)
            {
                smallest = array[i];
            }
        }

        return smallest;
    }
}
