using System;

namespace RevitMiniProject
{
    class Element
    {
        // Variables
        public int ElementId;
        public string Category;
        public string FamilyName;
        public string Level;
        public double Length;

        // Constructor
        public Element(int elementId, string category, string familyName, string level, double length)
        {
            ElementId = elementId;
            Category = category;
            FamilyName = familyName;
            Level = level;
            Length = length;
        }

        // Display element details
        public void Display()
        {
            Console.WriteLine("------------------------------------");
            Console.WriteLine("Element ID : " + ElementId);
            Console.WriteLine("Category   : " + Category);
            Console.WriteLine("Family     : " + FamilyName);
            Console.WriteLine("Level      : " + Level);
            Console.WriteLine("Length     : " + Length);
        }

        // Convert object into file format
        public string GetData()
        {
            return ElementId + "," + Category + "," + FamilyName + "," + Level + "," + Length;
        }
    }
}