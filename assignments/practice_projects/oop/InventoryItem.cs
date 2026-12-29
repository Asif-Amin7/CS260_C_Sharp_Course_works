using System;

class InventoryItem
{
    string name;
    string rarity;
    double weight;

    public InventoryItem(string name, string rarity, double weight)
    {
        this.name = name;
        this.rarity = rarity;
        this.weight = weight;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name: {name}, Rarity: {rarity}, Weight: {weight}");
    }
}