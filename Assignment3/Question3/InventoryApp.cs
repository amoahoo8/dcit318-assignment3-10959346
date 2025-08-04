using System;
using System.Collections.Generic;
using System.IO;

namespace Assignment3.Question3
{
    public class Item
    {
        public int Id;
        public string Name;
        public int Quantity;

        public Item(int id, string name, int quantity)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
        }

        public override string ToString() =>
            $"ID: {Id}, Name: {Name}, Quantity: {Quantity}";
    }

    public class Inventory
    {
        private List<Item> _items = new();
        private const string filePath = "inventory.txt";

        public void AddItem(Item item)
        {
            _items.Add(item);
            SaveToFile();
            Console.WriteLine($"Item '{item.Name}' added successfully with quantity {item.Quantity}.");
        }

        public void RemoveItem(int id)
        {
            var item = _items.Find(i => i.Id == id);
            if (item != null)
            {
                _items.Remove(item);
                SaveToFile();
                Console.WriteLine($"Item '{item.Name}' removed successfully.");
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
        }

        public void DisplayItems()
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("No items in inventory.");
                return;
            }

            Console.WriteLine("\n Current Inventory:");
            foreach (var item in _items)
            {
                Console.WriteLine(item);
            }
        }

        public void LoadFromFile()
        {
            if (!File.Exists(filePath)) return;

            _items.Clear();
            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split(',');
                if (parts.Length == 3 &&
                    int.TryParse(parts[0], out int id) &&
                    int.TryParse(parts[2], out int qty))
                {
                    _items.Add(new Item(id, parts[1], qty));
                }
            }
        }

        private void SaveToFile()
        {
            List<string> lines = new();
            foreach (var item in _items)
            {
                lines.Add($"{item.Id},{item.Name},{item.Quantity}");
            }
            File.WriteAllLines(filePath, lines);
        }
    }

    public class InventoryApp
    {
        public void Run()
        {
            var inventory = new Inventory();
            inventory.LoadFromFile();

            while (true)
            {
                Console.WriteLine("\n=== Warehouse Inventory Menu ===");
                Console.WriteLine("1. View Items");
                Console.WriteLine("2. Add Item");
                Console.WriteLine("3. Remove Item");
                Console.WriteLine("4. Exit to Main Menu");

                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        inventory.DisplayItems();
                        break;

                    case "2":
                        try
                        {
                            Console.Write("Enter Item ID: ");
                            int id = int.Parse(Console.ReadLine());

                            Console.Write("Enter Item Name: ");
                            string name = Console.ReadLine();

                            Console.Write("Enter Quantity: ");
                            int qty = int.Parse(Console.ReadLine());

                            inventory.AddItem(new Item(id, name, qty));
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid input. Please enter numbers for ID and Quantity.");
                        }
                        break;

                    case "3":
                        try
                        {
                            Console.Write("Enter Item ID to remove: ");
                            int remId = int.Parse(Console.ReadLine());
                            inventory.RemoveItem(remId);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid input. Please enter a number for the ID.");
                        }
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }
    }
}
