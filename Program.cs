using System;
using System.IO;

namespace FantasyGameManager;

public class InventoryItem //base class that stores and prints items in inventory 
{
    public String Name
    {
        get; set;
    }

    public String Rarity
    {
        get; set;
    }

    public double Weight
    {
        get; set;
    }

    public InventoryItem(string name, string rarity, double weight)
    {
        Name = name;
        Rarity = rarity;
        Weight = weight;
    }

    public virtual void DisplayInfo() //prints info about item
    {
        Console.WriteLine($"{Name.PadRight(20)} [{Rarity.PadRight(10)}] - Weight: {Weight.ToString("F2").PadRight(6)}");
    }
}

public class MagicalItem : InventoryItem, IComparable<MagicalItem> //inherits from MagicalItem and IComparable
{
    public int PowerLevel
    {
        get; set;
    }

    public MagicalItem(string name, string rarity, double weight, int powerLevel) : base(name, rarity, weight)  
    {
        PowerLevel = powerLevel;
    }

    public override void DisplayInfo() //overrides DisplayInfo from base class with the addition of power level
    {
        Console.WriteLine($"{Name.PadRight(20)} [{Rarity.PadRight(10)}] - Weight: {Weight.ToString("F2").PadRight(6)} Power: {PowerLevel}");
    }
    public int CompareTo(MagicalItem other) //compares two magical items by powerlevel
    {
        return other.PowerLevel.CompareTo(this.PowerLevel);
    }
}

class Inventory<T> where T : IComparable<T> //generic class for arrays
{
    public T[] Items
    {
        get;
        private set;
    }

    public int Count
    {
        get; set;
    }

    public Inventory(int capacity, T defaultValue) //initilizes array size and sets all items to a default value
    {
        Items = new T[capacity];

        for (int i = 0; i < capacity; i++)
        {
            Items[i] = defaultValue;
        }
    }

    public void AddItem(T item) //checks if array is full, then adds a new item to the next available spot in array
    {
        if (Count < Items.Length)
        {
            Items[Count++] = item;
        }
        else
        {
            Console.WriteLine("Inventory in full!");
        }
    }

    public T GetItem(int index) //checks if index is valid and if araay us empty, then returns item at index position
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("The inventory is empty.");
        }

        if (index < 0 || index >= Count)
        {
            throw new IndexOutOfRangeException("Invalid index.");
        }

        return Items[index];
    }

    public void SortInventory() //sorts array that uses the COmpareTo defined previously
    {
        Array.Sort(Items);
    }
}

public class Program
{
    static void Main(string[] args)
    {
        Inventory<MagicalItem> Inventory = new Inventory<MagicalItem>(5, new MagicalItem("N/A", "N/A", 0, 0));

        try //trys executing the code below 
        {
            using (StreamReader reader = new StreamReader("magical_items.txt"))
            {
                string line = "";
                while ((line = reader.ReadLine()) != null) //parses data into diff variables and uses those to create a MagicalItem object, then adds it to the inventory
                {
                    string[] item = line.Split(','); 

                    string name = item[0];
                    string rarity = item[1];
                    double weight = double.Parse(item[2]);
                    int powerLevel = int.Parse(item[3]);

                    MagicalItem magicalItem = new MagicalItem(name, rarity, weight, powerLevel);
                    Inventory.AddItem(magicalItem);
                }
            }

            Inventory.SortInventory(); //sorts inventory

            Console.WriteLine("SORTED INVENTORY (by Power Level):");

            foreach (MagicalItem item in Inventory.Items) //prints each tiem in sorted inventory
            {
                item.DisplayInfo();
            }

            using (StreamWriter writer = new StreamWriter("sorted_inventory.txt")) //writes the sorted invenotry details to a new file
            {
                foreach (MagicalItem item in Inventory.Items)
                {
                    writer.WriteLine($"{item.Name},{item.Rarity},{item.Weight},{item.PowerLevel}");
                }
            }
        }
        catch (FileNotFoundException) //catches if the file is not found
        {
            Console.WriteLine("magical_items.txt was not found.");
        }
        catch (Exception ex) //catches any other exceptions
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    } 
}
