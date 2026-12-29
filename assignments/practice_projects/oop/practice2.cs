using System;
using System.IO;
using System.Collections.Generic;    

namespace Practice2
{  
    class Program
    {
        static void Main(string[] args)
{
    using (StreamWriter writer = new StreamWriter("magical_itemms.txt"))
    {
        writer.WriteLine("Sword of Truth,Legendary,5.2,95");
        writer.WriteLine("Healing Potion,Common,0.5,25");
        writer.WriteLine("Amulet of Wisdom,Rare,1.1,65");
        writer.WriteLine("Boots of Speed,Uncommon,3.0,42");
        writer.WriteLine("Dragon Scale Shield,Legendary,15.7,88");
    } // Writer is closed here before reading.

    MagicalItrem defaultItem =
        new MagicalItrem("Empty", "None", 0, 0);

    Inventory<MagicalItrem> inventory =
        new Inventory<MagicalItrem>(100, defaultItem);

    using (StreamReader reader =
           new StreamReader("magical_itemms.txt"))
    {
        string? line;

        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split(',');

            if (parts.Length != 4)
                throw new FormatException(
                    $"Expected four values in line: {line}");

            string name = parts[0].Trim();
            string rarity = parts[1].Trim();

            double weight = double.Parse(parts[2]);
            int powerLevel = int.Parse(parts[3]);

            MagicalItrem item = new MagicalItrem(
                name, rarity, weight, powerLevel);

            inventory.AddItem(item);
        }
    }

    inventory.SortInventory();
}
    }
}