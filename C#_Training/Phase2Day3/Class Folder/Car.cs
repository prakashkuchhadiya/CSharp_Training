using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day3.Class_Folder
{
    internal class Car
    {
        public string brand;
        public int speed;

        public void DisplayCar()
        {
            Console.WriteLine($"Car Brand: {brand}");
            Console.WriteLine($"Car Speed: {speed} km/h");
        }
    }
}
