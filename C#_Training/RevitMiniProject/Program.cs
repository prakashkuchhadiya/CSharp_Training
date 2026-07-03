using RevitMiniProject;
using System;

namespace RevitMiniProject
{
    class Program
    {
        static void Main(string[] args)
        {
            ElementManager manager = new ElementManager();

            // Load existing data from file
            manager.LoadFromFile();

            int choice;

            do
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("      REVIT ELEMENT MANAGER");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Element");
                Console.WriteLine("2. Display All Elements");
                Console.WriteLine("3. Search Element");
                Console.WriteLine("4. Delete Element");
                Console.WriteLine("5. Total Elements");
                Console.WriteLine("6. Save Data");
                Console.WriteLine("7. Exit");
                Console.WriteLine("========================================");

                Console.Write("Enter your choice : ");
                choice = Convert.ToInt32(Console.ReadLine());

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        manager.AddElement();
                        break;

                    case 2:
                        manager.DisplayElements();
                        break;

                    case 3:
                        manager.SearchElement();
                        break;

                    case 4:
                        manager.DeleteElement();
                        break;

                    case 5:
                        manager.TotalElements();
                        break;

                    case 6:
                        manager.SaveToFile();
                        break;

                    case 7:
                        manager.SaveToFile();
                        Console.WriteLine("Thank You...");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice.");
                        break;
                }

                if (choice != 7)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }

            } while (choice != 7);
        }
    }
}