using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Day4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1 - Output highest value
            int value1 = 25;
            int value2 = 50;
            Console.WriteLine(Math.Max(value1, value2));

            // Task 2 - output square root
            int sRoot = 144;
            Console.WriteLine(Math.Sqrt(sRoot));

            // Task 3 - assign text value
            string partName = "Gearbox";

            // Task 4 - find char count
            Console.WriteLine(partName.Length);

            // Task 5 - output lowest value
            double valueA = 0.05;
            double valueB = 0.02;
            Console.WriteLine(Math.Min(valueA, valueB));

            // Task 6 - Concatenate string
            string lable1 = "Axis";
            string lable2 = "X";
            Console.WriteLine(lable1 + lable2);

            // Task 7 - Concatenate string.count
            string value6A = "Bolt";
            string value6B = " ";
            string value6C = "M8";
            string name = string.Concat(value6A, value6B, value6C);
            Console.WriteLine(name);

            // Task 8 - maths result
            int A = 15;
            int B = 30;
            Console.WriteLine(A + B);

            // Task 9 - Concatenate string (int) result
            string num1 = "15";
            string num2 = "30";
            Console.WriteLine(num1 + num2);
            /* Result will be 1530. because its string and 
             * string give Concatenate result not Maths Result */

            // Task 10 - Concatenate int result
            string componentName = "Chair";
            string toleranceValue = "10'";
            Console.WriteLine($"The Component {componentName} has a tolerance of {toleranceValue}");

            // Task 11 - index print
            string assembly = "Chassis";
            Console.WriteLine(assembly[0]);

            // Task 12 - index print
            string tool = "Wrench";
            Console.WriteLine(tool[1]);

            // Task  13 - letter finding using index
            string comPo = "Bearing";
            Console.WriteLine(comPo.IndexOf("r"));

            // Task 14 - find letter and extract through index
            string serial = "PN-8849-XYZ";
            int indexP = serial.IndexOf("-");
            string remainName = serial.Substring(indexP +1);
            Console.WriteLine(remainName);

            // Task 15 - fix "" error
            string dimension = "The cut is \"5 inches\" deep.";
            Console.WriteLine(dimension);

            // Task 16 - path with \ 
            string pathDir = "C:\\Drawings\\New\\Assembly.dwg";
            Console.WriteLine(pathDir);

            // Task 17 - find max bounding box and get square root
            int[] boxs = { 45, 60 };
            int resultBox = boxs.Max();
            double resultRoot = Math.Sqrt(resultBox);
            Console.WriteLine(resultRoot);

            // Task 18 - string on new line
            string BOM_List = "Part A\nPart B\nPart C";
            Console.WriteLine(BOM_List);

            // Task 19 - ' and " in one line.
            string lable19 = "Engineer\'s Note: \"Verify Clearance\".";
            Console.WriteLine(lable19);

            // Task 20 - index -1 use
            string name20 = "AutoCAD";
            char result20 = name20[name20.Length - 1];
            Console.WriteLine(result20);
        }
    }
}
