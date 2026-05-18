using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Exrecise - 1, 2
            // Baseline engine speed
            int rpm = 3500;

            // Exrecise - 3
            int x = 10, y = 20, z = 30;

            // Exrecise - 4
            const double Pi = 3.14159;

            // Exrecise - 5
            string systemStatus = "Nominal";

            // Exrecise - 6
            Console.WriteLine(systemStatus);

            // Exrecise - 7
            int shaftDiameter = 5;
            double preciseDiameter = shaftDiameter;

            // Exrecise - 8
            string part = "Valve";
            Console.WriteLine("Inspecting part: " + part);

            // Exrecise - 9
            double tolerance = 0.99;
            int clmapedTolerance = (int)tolerance;

            // Exrecise - 10
            int errorCodes = 404;
            string errorLog = Convert.ToString(errorCodes);

            // Exrecise - 11
            bool isClashDetected = false;

            // Exrecise - 12
            char qualityCode = 'B';

            // Exrecise - 13
            double exactRatio = 4.75;
            int baseRatio = (int)exactRatio;
            Console.WriteLine("Base Ratio is " + baseRatio);

            // Exrecise - 14
            string inputLength = "15.5";
            double length = Convert.ToDouble(inputLength);
            double doubledLength = length * 2;

            // Exrecise - 15
            const int maxRPM = 5000;
            //maxRPM = 6000;
            /* Value can not be assigned as maxRPM is Constant
             * This means value is fixed */

            // Exrecise - 16
            int X = 10;
            double Y = 5.5;
            double result = X + Y; // Implicit Casting Flow, smaller to larger type.

            // Exrecise - 17
            bool powerOn = true;
            string status = Convert.ToString(powerOn);
            Console.WriteLine(status);

            // Exrecise - 18
            double weight = 45.8;
            int roundedWeight = (int)weight;
            Console.WriteLine("Rounded Weight: " + roundedWeight); // Here it became int 45 from double 45.8
        }
    }
}
