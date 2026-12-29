using System;

public partial class AnimalRegistry
{
    public void PrintAll()
    {
        for (int i = 0; i < Animals.Count; i++)
        {
            Animal animal = Animals.GetItem(i);
            Console.WriteLine(animal.ToDisplayString());
        }
    }
}
