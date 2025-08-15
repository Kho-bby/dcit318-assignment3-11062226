using System;
using FinanceManagement;

namespace FinanceManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var app = new FinanceApp();
            app.Run();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();  
        }
    }
}