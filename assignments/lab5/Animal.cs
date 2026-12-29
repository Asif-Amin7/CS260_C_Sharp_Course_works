using System;

public abstract class Animal : IComparable<Animal>
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public int CompareTo(Animal? other)
    {
        if (other == null)
        {
            return 1;
        }

        return Age.CompareTo(other.Age);
    }

    public abstract string Speak();
}
