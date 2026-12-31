using System;
using System.Collections.Generic;

namespace RetailInventorySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create product lists
            List<int> productIds = new List<int>() { 1, 2, 3 };

            List<string> productNames = new List<string>()
            {
                "Laptop", "Mouse", "Keyboard"
            };

            List<int> productStock = new List<int>() { 10, 20, 15 };

            int choice = 0;

            while (choice != 5)
            {
                Console.WriteLine("==============================");
                Console.WriteLine(" RETAIL INVENTORY MANAGEMENT ");
                Console.WriteLine("==============================");

                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Add New Product");
                Console.WriteLine("3. Add Stock");
                Console.WriteLine("4. Sell Product");
                Console.WriteLine("5. Exit");

                Console.WriteLine("==============================");

                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("You selected option: " + choice);
                Console.WriteLine();
            }

            Console.WriteLine("Thank you for using the system!");

            // Testing my first Git commit
        }
    }
}