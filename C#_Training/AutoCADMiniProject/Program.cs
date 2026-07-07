using System;

namespace AutoCADMiniProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LayerManager layerManager = new LayerManager();

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("     Layer Management System");
                Console.WriteLine("================================");
                Console.WriteLine("1. Create Layer");
                Console.WriteLine("2. View Layer");
                Console.WriteLine("3. Freeze Layer");
                Console.WriteLine("4. Lock Layer");
                Console.WriteLine("5. Exit");

                Console.Write("\nEnter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":

                        Console.Write("Enter Layer Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter Layer Color: ");
                        string color = Console.ReadLine();

                        layerManager.CreateLayer(name, color);

                        Console.WriteLine("\nLayer created successfully.");
                        Console.ReadKey();
                        break;

                    case "2":

                        layerManager.ShowLayer();

                        Console.ReadKey();
                        break;

                    case "3":
                        layerManager.FreezeLayer();
                        Console.WriteLine("Layer frozen successfully.");
                        Console.ReadKey();
                        break;

                    case "4":
                        layerManager.LockLayer();
                        Console.WriteLine("Layer locked successfully.");
                        Console.ReadKey();
                        break;

                    default:

                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}