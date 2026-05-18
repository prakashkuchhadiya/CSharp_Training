using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Assignment 1
            Console.WriteLine("Enter PartName: ");
            string partName = Console.ReadLine();
            Console.WriteLine("Part Name is : " + partName);

            // Assignment 2
            Console.WriteLine("Enter Edge Length: ");
            int edgeLength = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Edge Length is : " + edgeLength);

            // Assignment 3
            int baseTihckness = 20;
            int bossHeight = 50;
            int totalHeight = baseTihckness + bossHeight;
            Console.WriteLine(totalHeight);

            // Assignment 4
            int holeDiameter = 30;
            int plateWidth = 70;
            int substract = plateWidth - holeDiameter;
            Console.WriteLine(substract);

            // Assignment 5
            int gearToothCount = 100;
            gearToothCount++;

            // Assignment 6
            double weight = 60.5;
            weight *= 3;
            Console.WriteLine(weight);

            // Assignment 7
            Console.WriteLine("Enter Beam Length: ");
            int beamLength = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter devisor: ");
            int devisor = Convert.ToInt32(Console.ReadLine());
            int result = beamLength % devisor;
            if (result == 0)
            {
                Console.WriteLine("It is 0");
            }
            else
            {
                Console.WriteLine("Its not Zero");

            }

            // Assignment 8
            Console.WriteLine("Enter Shaft Dia: ");
            int shaftDiameter = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Bearing Dia: ");
            int bearingDiameter = Convert.ToInt32(Console.ReadLine());
            bool resultDia = shaftDiameter == bearingDiameter;
            Console.WriteLine(resultDia);

            // Assignment 9
            Console.WriteLine("Enter Clearance Gap(in decimal) :");
            double clearanceGap = Convert.ToDouble(Console.ReadLine());
            if (clearanceGap > 0.5)
            {
                Console.WriteLine("Its greater than 0.5");
            }
            else
            {
                Console.WriteLine("It less than the 0.5");
            }

            // Assignment 10
            Console.WriteLine("Enter Weight 1: ");
            double weight1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter Weight 2: ");
            double weight2 = Convert.ToDouble(Console.ReadLine());
            bool wResult = weight1 >= weight2;
            Console.WriteLine(wResult);

            // Assignment 11
            Console.WriteLine("Enter Length: ");
            int length = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Width: ");
            int width = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Height: ");
            int height = Convert.ToInt32(Console.ReadLine());
            int volume = length * width * height;
            Console.WriteLine(volume);

            // Assignment 12
            Console.WriteLine("Enter Dimension: ");
            int a = Convert.ToInt32(Console.ReadLine());
            a = a - 5;
            Console.WriteLine(a);

            // Assignment 13
            Console.WriteLine("Enter Width: ");
            int width13 = Convert.ToInt32(Console.ReadLine());
            bool result13 = width13 > 10 && width13 < 50;
            Console.WriteLine(result13);

            // Assignment 14
            Console.WriteLine("Enter Material: ");
            string materialS = Console.ReadLine();
            string material = "Steel";
            bool isMaterialSteel = material == materialS;
            string material2 = "Aluminum";
            bool isMaterialAluminum = material2 == materialS;
            bool result14 = isMaterialSteel || isMaterialAluminum;

            if (materialS == "Steel" || materialS == "Aluminum")
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }

            // Assignment 15
            Console.WriteLine("Enter Machine X Coordinate: ");
            int xCordinate = Convert.ToInt32(Console.ReadLine());
            int tavelLimit = 50;
            bool result15 = !(xCordinate > tavelLimit);

            if (!(xCordinate < 10 && xCordinate > 100))
            {
                Console.WriteLine("The Machine is inside travel limit");
            }
            else
            {
                Console.WriteLine("The Machine is outside travel limit");
            }

            // Assignment 16
            Console.WriteLine("Enter Geometry size: ");
            int input = Convert.ToInt32(Console.ReadLine());
            input += 2;
            int maxTolerance = 50;
            bool result16 = input <= maxTolerance;
            Console.WriteLine(result16);

            //Assignment 17
            Console.WriteLine("Enter Name: ");
            int name = Convert.ToInt32(Console.ReadLine());

            // Assignment 18
            Console.WriteLine("Enter StartPos: ");
            int startPos = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Step Size: ");
            int stepSize = Convert.ToInt32(Console.ReadLine());

            startPos = startPos + stepSize;
            Console.WriteLine(startPos);
            startPos = startPos + stepSize;
            Console.WriteLine(startPos);
            startPos = startPos + stepSize;
            Console.WriteLine(startPos);

            // Assignment 19
            Console.WriteLine("Enter X: ");
            int X19 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Y: ");
            int Y19 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Z: ");
            int Z19 = Convert.ToInt32(Console.ReadLine());
            bool result19 = X19 > 0 && Y19 > 0 && Z19 > 0 && X19 < 100;
            Console.WriteLine(result19);

            //// Assignment 20
            Console.WriteLine("Enter Count: ");
            int count = Convert.ToInt32(Console.ReadLine());
            count--;
            int countResult = count * 5;
            bool comparision = countResult == 20;
            Console.WriteLine(comparision);

        }
    }
}
