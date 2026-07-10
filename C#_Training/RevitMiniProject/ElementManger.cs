using System;
using System.IO;

namespace RevitMiniProject
{
    class ElementManager
    {
        Element[] elements = new Element[100];
        int count = 0;

        string filePath = "Elements.txt";

        // Add Element
        public void AddElement()
        {
            Console.Write("Enter Element ID : ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Category : ");
            string category = Console.ReadLine();

            Console.Write("Enter Family Name : ");
            string family = Console.ReadLine();

            Console.Write("Enter Level : ");
            string level = Console.ReadLine();

            Console.Write("Enter Length : ");
            double length = Convert.ToDouble(Console.ReadLine());

            elements[count] = new Element(id, category, family, level, length);
            count++;

            Console.WriteLine("Element Added Successfully.");
        }

        // Display All Elements
        public void DisplayElements()
        {
            if (count == 0)
            {
                Console.WriteLine("No Elements Found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                elements[i].Display();
            }
        }

        // Search Element
        public void SearchElement()
        {
            Console.Write("Enter Element ID : ");
            int id = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (elements[i].ElementId == id)
                {
                    Console.WriteLine("Element Found");
                    elements[i].Display();
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Element Not Found.");
            }
        }

        // Delete Element
        public void DeleteElement()
        {
            Console.Write("Enter Element ID : ");
            int id = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (elements[i].ElementId == id)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        elements[j] = elements[j + 1];
                    }

                    count--;
                    found = true;

                    Console.WriteLine("Element Deleted Successfully.");
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Element Not Found.");
            }
        }

        // Count Elements
        public void TotalElements()
        {
            Console.WriteLine("Total Elements = " + count);
        }

        // Save File
        public void SaveToFile()
        {
            StreamWriter writer = new StreamWriter(filePath);

            for (int i = 0; i < count; i++)
            {
                writer.WriteLine(elements[i].GetData());
            }

            writer.Close();

            Console.WriteLine("Data Saved Successfully.");
        }

        // Load File
        public void LoadFromFile()
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            StreamReader reader = new StreamReader(filePath); // SR open the file for reading

            count = 0;

            while (!reader.EndOfStream) // endofstream is a property that returns true
                                        // if the end of the stream has been reached
            {
                string line = reader.ReadLine(); // read line from the file

                string[] data = line.Split(',');

                int id = Convert.ToInt32(data[0]);
                string category = data[1];
                string family = data[2];
                string level = data[3];
                double length = Convert.ToDouble(data[4]);

                elements[count] = new Element(id, category, family, level, length);
                count++;
            }

            reader.Close(); // close the file
        }
    }
}