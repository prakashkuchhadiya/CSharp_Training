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

        // Task 9 - overloaded method with int and double parameters
        static void CutMaterial(int length)
        {
            Console.WriteLine($"Cutting material to length: {length} cm");
        }
        static void CutMaterial(double length)
        {
            Console.WriteLine($"Cutting material to length: {length} cm");
        }

        // Task 10 - required parameter and default parameter
        static void AssemblyPart(int partID, bool autoSet = true, double pressure = 5.0)
        {
            Console.WriteLine($"Assembling Part ID: {partID}, AutoSet: {autoSet}, Pressure: {pressure} PSI");
        }

        // Task 11 - method returning boolean value
        static bool PassTolerance(double measurement)
        {
            return (measurement > 9.9 && measurement < 10.1);
        }

        // Task 12 - method into method
        static int CalculateTolerance(int value)
        {
            Console.WriteLine("Value received in MethodA: " + value);
            return value * 2;
        }

        static int CheckTolerance(int tolValue)
        {            
            return tolValue;
        }

        // Task 13 - method with different parameter types
        static void CalculateStress()
        {
            Console.WriteLine("Calculating Stress...");
        }

        static void CalculateStress(int force, int area)
        {
            int stress = force / area;
            Console.WriteLine($"Calculated Stress: {stress} Pa");
        }

        static void CalculateStress(string material, double area)
        {
            
            Console.WriteLine($"Calculating Stress for {material} with area {area} cm^2");
        }

        // Task 14 - return invoice with material and quantity
        static string GenerateInvoice(string material, int quantity)
        {
            double pricePerUnit = 10.0; // Example price
            double total = pricePerUnit * quantity;
            return $"Invoice: {quantity} units of {material} at {pricePerUnit} each. Total: {total}";
        }

        // Task 15 - method into method with return value
        static int FabircatePart()
        {
            Console.WriteLine(" Enter Fabricating Part ID: ");
            int partID = Convert.ToInt32(Console.ReadLine());
            return partID * 10; // Example fabrication time in minutes
        }

        static void TestPart(int partID)
        {
            partID = FabircatePart();
            Console.WriteLine($"Fabrication Time: {partID} minutes");
        }

        // Task 16 - method with overloading and default parameter
        static void ProcessData(int id, string mode = "Fast")
        {
            id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Processing data for ID: {id} in {mode} mode");
        }

        static void ProcessData(double reading)
        {
            Console.WriteLine($"Processing data with reading: {reading}");
        }

        // Task 17 - 
        static void TightenBolt(double currentTorque)
        {
            if (currentTorque >= 50)
            {
                return;
            }
            Console.WriteLine("Current torque: " + currentTorque);
            TightenBolt(currentTorque + 5.8);
        }

        // Task 18 - for start main program
        static void StartSystem()
        {
            Console.WriteLine("System Starting...");
        }
        static void ProcessData(int id)
        {
            Console.WriteLine($"Processing data for ID: {id} in default mode");
        }

        static void ProcessData (string id)
        {
            Console.WriteLine($"Processing data for ID: {id} in string mode");
        }

        static void LogResult(string status = "Complete", int id = 0)
        {
            Console.WriteLine($"Result: {id} - {status}");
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

            CutMaterial(25);
            CutMaterial(25.5);

            AssemblyPart(101);

            PassTolerance(10.05);

            int resultoTolrn = CheckTolerance(CalculateTolerance(10));

            CalculateStress();
            CalculateStress(100, 50);
            CalculateStress("Steel", 200.0);

            string invoice = GenerateInvoice("Aluminum", 5);
            Console.WriteLine(invoice);

            TestPart(3);

            ProcessData(108);        // Calls the int version with default mode
            ProcessData(45.6);       // Calls the double version
            ProcessData(200, "SLOW"); // Calls the int version with explicit mode

            TightenBolt(2);

                StartSystem();
                ProcessData(123);        // Calls the int version with default mode
                ProcessData("ABC123");  // Calls the string version
                LogResult("Success", 123);
        }
    }
}
