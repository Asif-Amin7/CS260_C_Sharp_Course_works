using System;
using System.Globalization;
using System.IO;

/// <summary>
/// Represents an item in the game's inventory.
/// </summary>
public class InventoryItem
{
    /// <summary>Gets or sets the item's name.</summary>
    public string Name { get; set; }

    /// <summary>Gets or sets the item's rarity.</summary>
    public string Rarity { get; set; }

    /// <summary>Gets or sets the item's weight.</summary>
    public double Weight { get; set; }

    /// <summary>
    /// Creates an inventory item with its name, rarity, and weight.
    /// </summary>
    /// <param name="name">The item's name.</param>
    /// <param name="rarity">The item's rarity.</param>
    /// <param name="weight">The item's weight.</param>
    public InventoryItem(string name, string rarity, double weight)
    {
        Name = name;
        Rarity = rarity;
        Weight = weight;
    }

    /// <summary>
    /// Displays the item's basic details.
    /// </summary>
    public virtual void DisplayInfo()
    {
        string rarityText = "[" + Rarity + "]";
        Console.WriteLine($"{Name,-23} {rarityText,-15} - Weight: {Weight,5:F2}");
    }
}

/// <summary>
/// Represents a magical item that can be compared by power level.
/// </summary>
public class MagicalItem : InventoryItem, IComparable<MagicalItem>
{
    /// <summary>Gets or sets the item's power level.</summary>
    public int PowerLevel { get; set; }

    /// <summary>
    /// Creates a magical item with its basic details and power level.
    /// </summary>
    /// <param name="name">The item's name.</param>
    /// <param name="rarity">The item's rarity.</param>
    /// <param name="weight">The item's weight.</param>
    /// <param name="powerLevel">The item's power level.</param>
    public MagicalItem(string name, string rarity, double weight, int powerLevel)
        : base(name, rarity, weight)
    {
        PowerLevel = powerLevel;
    }

    /// <summary>
    /// Displays the item's details, including its power level.
    /// </summary>
    public override void DisplayInfo()
    {
        string rarityText = "[" + Rarity + "]";
        Console.WriteLine($"{Name,-23} {rarityText,-15} - Weight: {Weight,5:F2}   Power: {PowerLevel}");
    }

    /// <summary>
    /// Compares items so that higher power levels come first.
    /// </summary>
    /// <param name="other">The item to compare with this item.</param>
    /// <returns>A comparison result for descending power order.</returns>
    public int CompareTo(MagicalItem other)
    {
        if (other == null)
        {
            return -1;
        }

        return other.PowerLevel.CompareTo(PowerLevel);
    }
}

/// <summary>
/// Stores comparable items in an array with a fixed capacity.
/// </summary>
/// <typeparam name="T">An item type that implements IComparable.</typeparam>
public class Inventory<T> where T : IComparable<T>
{
    /// <summary>Stores the inventory items.</summary>
    private T[] Items;

    /// <summary>Gets the number of items currently in the inventory.</summary>
    public int Count { get; private set; }

    /// <summary>
    /// Creates an empty inventory and fills its unused slots with a default value.
    /// </summary>
    /// <param name="capacity">The maximum number of items.</param>
    /// <param name="defaultValue">The initial value for each unused slot.</param>
    /// <exception cref="ArgumentOutOfRangeException">The capacity is negative.</exception>
    public Inventory(int capacity, T defaultValue)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException("capacity", "Capacity cannot be negative.");
        }

        Items = new T[capacity];
        Count = 0;

        for (int i = 0; i < Items.Length; i++)
        {
            Items[i] = defaultValue;
        }
    }

    /// <summary>
    /// Adds an item to the next available array position.
    /// </summary>
    /// <param name="item">The item to add.</param>
    /// <exception cref="InvalidOperationException">The inventory is full.</exception>
    public void AddItem(T item)
    {
        if (Count == Items.Length)
        {
            throw new InvalidOperationException("The inventory is full.");
        }

        Items[Count] = item;
        Count++;
    }

    /// <summary>
    /// Returns the item at a valid, occupied array position.
    /// </summary>
    /// <param name="index">The zero-based position of the item.</param>
    /// <returns>The item at the requested position.</returns>
    /// <exception cref="InvalidOperationException">The inventory is empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The index is invalid.</exception>
    public T GetItem(int index)
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("The inventory is empty.");
        }

        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException("index", "The item index is invalid.");
        }

        return Items[index];
    }

    /// <summary>
    /// Sorts the occupied positions using each item's CompareTo method.
    /// </summary>
    public void SortInventory()
    {
        Array.Sort(Items, 0, Count);
    }
}

/// <summary>
/// Loads, sorts, displays, and saves the magical item inventory.
/// </summary>
public class Program
{
    /// <summary>
    /// Reads magical_items.txt and writes the sorted items to sorted_inventory.txt.
    /// </summary>
    public static void Main()
    {
        // Use decimal points for weights, as shown in the assignment's files.
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Inventory<MagicalItem> inventory = new Inventory<MagicalItem>(100, null);

        using (StreamReader reader = new StreamReader("magical_items.txt"))
        {
            string line = reader.ReadLine();

            while (line != null)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    string[] parts = line.Split(',');
                    string name = parts[0].Trim();
                    string rarity = parts[1].Trim();
                    double weight = double.Parse(parts[2]);
                    int powerLevel = int.Parse(parts[3]);

                    MagicalItem item = new MagicalItem(name, rarity, weight, powerLevel);
                    inventory.AddItem(item);
                }

                line = reader.ReadLine();
            }
        }

        inventory.SortInventory();

        // Copy only the stored items so foreach does not visit unused slots.
        MagicalItem[] sortedItems = new MagicalItem[inventory.Count];
        for (int i = 0; i < inventory.Count; i++)
        {
            sortedItems[i] = inventory.GetItem(i);
        }

        Console.WriteLine("SORTED INVENTORY (by Power Level):");
        foreach (MagicalItem item in sortedItems)
        {
            item.DisplayInfo();
        }

        using (StreamWriter writer = new StreamWriter("sorted_inventory.txt"))
        {
            foreach (MagicalItem item in sortedItems)
            {
                // Keep at least one decimal place, as in the sample output file.
                string weightText = item.Weight.ToString("0.0###############");
                writer.WriteLine(item.Name + "," + item.Rarity + "," + weightText + "," + item.PowerLevel);
            }
        }
    }
}
