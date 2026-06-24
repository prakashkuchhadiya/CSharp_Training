using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day3.Class_Folder
{
    internal class Employee
    {
        /*

Employee Info

Class: Employee
Properties: Name, ID, Salary
Method: DisplayDetails()
         */

        public string name;
        public int id;
        
        public void DisplayDetails()
        {
            Console.WriteLine($"Employee Name: {name}");
            Console.WriteLine($"Employee ID: {id}");
        }
    }
}
