using System;
using System.IO;

public class Program
{
    public static void Main(string[] args)
    {
        string path = "animal.txt";

        if (!File.Exists(path))
        {
            Console.WriteLine("Could not find animal.txt.");
            return;
        }

        AnimalRegistry registry = new AnimalRegistry();
        registry.LoadFromFile(path);

        Shelter<Animal> shelter = registry.Animals;
        Console.WriteLine("Loaded " + shelter.Count + " animals.");
        registry.PrintAll();

        if (shelter.Count == 0)
        {
            Console.WriteLine("There are no animals to report.");
            return;
        }

        Animal oldest = shelter.Max();
        Animal youngest = shelter.Min();

        Console.WriteLine();
        Console.WriteLine("Oldest: " + oldest.ToDisplayString());
        Console.WriteLine("Youngest: " + youngest.ToDisplayString());

        double totalAge = 0;

        for (int i = 0; i < shelter.Count; i++)
        {
            totalAge = totalAge + shelter.GetItem(i).Age;
        }

        double averageAge = totalAge / shelter.Count;

        Console.WriteLine();
        Console.WriteLine("Average age: {0:F2}", averageAge);
    }
}
