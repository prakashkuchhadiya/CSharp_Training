using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day3
{
    internal class Student
    {
        public static string name = "John Doe";
        public static int age = 20;
        public static int totalMarks;

        public static void StudentDetails()
        {
            Console.WriteLine($"Name: {name}" +
                $"\nAge: {age}");
        }

        public static int StudentMarks()
        {
            Console.WriteLine("Enter Mark 1" );
            int mark1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Mark 2");
            int mark2 = Convert.ToInt32(Console.ReadLine());

            totalMarks = mark1 + mark2;
            return totalMarks;
        }

        public static void StudentPassOrFail()
        {
            if (totalMarks >= 50)
            {
                Console.WriteLine("Student Passed");
            }
            else
            {
                Console.WriteLine("Student Failed");
            }
        }

    }
}
