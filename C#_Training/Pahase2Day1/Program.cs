using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day1
{
    internal class Program
    {

        //  Task 1 - void method with no parameters
        static void TriggerEstop()
        {
            Console.WriteLine("E-Stop Activated: System Halted");
        }

        // Task 2 - method to Calculate RPM
        static int CalculateRPM(int gears)
        {
            return gears * 100;
        }

        // Task 3 - void default string 
        static void EngageMotor(string mode = "Eco")
        {
            Console.WriteLine($"Motor Engaged in {mode} mode");
        }

        // Task 4 - void method with multiple parameters
        static void LogBluePrint(string author, string date)
        {
            Console.WriteLine($"BluePrint verified by {author} on {date}.");
        }

        // Task 5 - double arguments 
        static void CheckTolerance(double value)
        {
            if (value < 1.5 && value > -1.5)
            {
                Console.WriteLine($"Value {value} is within tolerance.");
            }
            else
            {
                Console.WriteLine($"Value {value} is out of tolerance.");
            }
        }

        // Task 6 - print sum of two arguments
        static void PrintSum(int a, int b)
        {
            Console.WriteLine($"The sum of {a} and {b} is {a + b}");
        }

        // Task 7 - store return value of method in variable
        static int CalculateTorque(int force, int distance)
        {
            return force * distance;
        }

        // Task 8 - three arguments out of sequence
        static void ConfigureMachine(int speed, string tooltype, string axis)
        {
            Console.WriteLine($"Machine Configured with Speed: {speed} RPM, Tool Type: {tooltype}, Axis: {axis}");
        }


        static void Main(string[] args)
        {
            TriggerEstop();

            Console.WriteLine("Enter Number of Gears: ");
            int gears = Convert.ToInt32(Console.ReadLine());
            int result = CalculateRPM(gears);
            Console.WriteLine($"Calculated RPM: {result}");

            EngageMotor();

            LogBluePrint("Prakash", "May 26, 2026");

            Console.WriteLine("Enter Tolerance Value: ");
            double toleranceValue = Convert.ToDouble(Console.ReadLine());
            CheckTolerance(toleranceValue);

            Console.WriteLine("Enter First Number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Second Number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());
            PrintSum(num1, num2);

            int finalTorque = CalculateTorque(50, 2);
            Console.WriteLine($"Calculated Torque: {finalTorque}");

            ConfigureMachine(tooltype: "Drill", speed: 150, axis: "X");

        }
    }
}
