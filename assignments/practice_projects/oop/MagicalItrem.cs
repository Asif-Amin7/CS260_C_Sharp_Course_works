using System;

class MagicalItrem : InventoryItem, IComparable <MagicalItrem>
{
   
    int powerlevel{get; }


    public MagicalItrem(string name, string rarity, double weight, int powerlevel)
        : base(name, rarity, weight)
    {
        this.powerlevel = powerlevel;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Powerlevel: {powerlevel}");
    }
    public int CompareTo(MagicalItrem? other)
    {
        
        if (other == null) return 1;
        return other.powerlevel.CompareTo(this.powerlevel);
    }

}