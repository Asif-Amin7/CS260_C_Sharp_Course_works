using System;
using System.IO;

public partial class AnimalRegistry
{
    public Shelter<Animal> Animals { get; private set; }

    public AnimalRegistry()
    {
        Animals = new Shelter<Animal>();
    }

    public void LoadFromFile(string path)
    {
        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "")
            {
                continue;
            }

            string[] parts = lines[i].Split(',');
            string type = parts[0].Trim();
            string name = parts[1].Trim();
            int age = int.Parse(parts[2].Trim());
            Animal animal;

            if (type == "Dog")
            {
                animal = new Dog(name, age);
            }
            else if (type == "Cat")
            {
                animal = new Cat(name, age);
            }
            else
            {
                throw new Exception("Unknown animal type: " + type);
            }

            Animals.Add(animal);
        }
    }
}
