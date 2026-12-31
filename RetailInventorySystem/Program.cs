namespace RetailInventorySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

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

            int choice = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("You selected option: " + choice);
        




    }
    }
}
