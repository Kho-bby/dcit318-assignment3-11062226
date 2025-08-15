using System;

class Program
{
    static void Main(string[] args)
    {
        string filePath = "inventory_data.json";

        // First session: seed data and save
        InventoryApp app = new InventoryApp(filePath);
        app.SeedSampleData();
        app.SaveData();

        // Simulate new session by creating a fresh instance
        Console.WriteLine("\n--- Simulating New Session ---\n");
        InventoryApp newApp = new InventoryApp(filePath);
        newApp.LoadData();
        newApp.PrintAllItems();
    }
}
