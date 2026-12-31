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
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("===== PRODUCT LIST =====");

                        for (int i = 0; i < productIds.Count; i++)
                        {
                            Console.WriteLine("Product ID: " + productIds[i]);
                            Console.WriteLine("Product Name: " + productNames[i]);
                            Console.WriteLine("Stock: " + productStock[i]);
                            Console.WriteLine("------------------------");
                        }

                        break;


                    case 2:
                        Console.Write("Enter Product ID: ");
                        int newId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Product Name: ");
                        string newName = Console.ReadLine();

                        Console.Write("Enter Initial Stock: ");
                        int newStock = Convert.ToInt32(Console.ReadLine());

                        productIds.Add(newId);
                        productNames.Add(newName);
                        productStock.Add(newStock);

                        Console.WriteLine("Product added successfully!");

                        break;

                    case 3:
                        Console.Write("Enter Product ID: ");
                        int searchId = Convert.ToInt32(Console.ReadLine());

                        int index = productIds.IndexOf(searchId);

                        if (index != -1)
                        {
                            Console.Write("Enter quantity to add: ");
                            int quantity = Convert.ToInt32(Console.ReadLine());

                            productStock[index] = productStock[index] + quantity;

                            Console.WriteLine("Stock updated successfully!");
                            Console.WriteLine("New Stock: " + productStock[index]);
                        }
                        else
                        {
                            Console.WriteLine("Product not found!");
                        }

                        break;


                    case 4:
                        Console.Write("Enter Product ID: ");
                        int sellId = Convert.ToInt32(Console.ReadLine());

                        int sellIndex = productIds.IndexOf(sellId);

                        if (sellIndex != -1)
                        {
                            Console.Write("Enter quantity to sell: ");
                            int sellQuantity = Convert.ToInt32(Console.ReadLine());

                            if (sellQuantity <= productStock[sellIndex])
                            {
                                productStock[sellIndex] = productStock[sellIndex] - sellQuantity;

                                Console.WriteLine("Sale successful!");
                                Console.WriteLine("Remaining Stock: " + productStock[sellIndex]);
                            }
                            else
                            {
                                Console.WriteLine("Not enough stock available!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Product not found!");
                        }

                        break;

                    case 5:
                        Console.WriteLine("Exiting the system...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }

                Console.WriteLine();
            }

            Console.WriteLine("Thank you for using the system!");

            // Testing my first Git commit
        }
    }
}