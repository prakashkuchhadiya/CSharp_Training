using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Student
    {
        public string Name;
        public int Marks;

        public void Display()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Marks: " + Marks);
        }

        public void MarksResult()
        {
            if (Marks >= 40)
            {
                Console.WriteLine($"{Name}: is PASS");
            }
            else
            {
                Console.WriteLine($"{Name}: is FAIL");
            }
        }
    }
}
