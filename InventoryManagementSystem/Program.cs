using System;
using WarehouseSystem;

namespace WarehouseRunner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var manager = new WareHouseManager();

            // i. Seed Data
            manager.SeedData();

            // iii. Print all groceries
            Console.WriteLine("\n--- Grocery Items ---");
            manager.PrintAllItems(manager.GroceriesRepo);

            // iv. Print all electronics
            Console.WriteLine("\n--- Electronic Items ---");
            manager.PrintAllItems(manager.ElectronicsRepo);

            Console.WriteLine("\n--- Testing Exceptions ---");

            // v.a Add duplicate item
            try
            {
                manager.ElectronicsRepo.AddItem(new ElectronicItem(1, "Tablet", 4, "Apple", 12));
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            // v.b Remove non-existent item
            manager.RemoveItemById(manager.GroceriesRepo, 99);

            // v.c Update with invalid quantity
            try
            {
                manager.ElectronicsRepo.UpdateQuantity(2, -5);
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\n=== End of Program ===");
        }
    }
}
