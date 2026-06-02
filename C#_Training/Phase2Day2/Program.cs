using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day2
{
    internal class Program
    {
        // Task 1 - class Bolt and field threadType
        class Bolt
        {
            public string threadType;
        }

        // Task 3
        class Bearing
        {
            public int innerDiameter;
        }

        // Task 5 - class Beam with method CalculateLoad
        class Beam
        {
            public void CalculateLoad()
            {
                Console.WriteLine("Calculating...");
            }
        }

        // Task M1 - class Gear with field toothCount and constructor
        class Gear
        {
            public int toothCount;

            // Constructor to initialize toothCount
            public Gear()
            {
                toothCount = 24; // Default value
            }
        }

        // Task M5
        public int flowRate;
        class Pump
        {
            public void StartPump()
            {
                int flowRate = 100; // Example flow rate
                Console.WriteLine($"Flow Rate: {flowRate}");
            }
        }

        // M6 Sensors
        class Sensor
        {
            public string status;

            public Sensor()
            {
                status = "Active";
            }
        }

        // Task M7 
        class Spring
        {
            int autoUpdate;
            public Spring()
            {
                autoUpdate = 1;

                int updateSpring = PreLoad();

                if ( updateSpring > autoUpdate)
                    autoUpdate = updateSpring;

                Console.WriteLine(autoUpdate);
            }
            int PreLoad()
            {
                return 15;
            }
        }

        // H1
        class CNC_Machine
        {
            int x_pos;
            int y_pos;
            public void MoveTo(int x, int y)
            {
                x_pos = x;
                y_pos = y;
                Console.WriteLine($"Moving to X: {x_pos}, Y: {y_pos}");
            }
        }

        // H2
        class Piston
        {
            int bore;
            public Piston()
            {
                bore = 80;
            }
            
            public Piston(int x)
            {
                x = bore;
            }
        }

        // H3
        class EngineAssembly
        {
            Piston p1, p2, p3, p4;

            public EngineAssembly()
            {
                p1 = new Piston(50);
                p2 = new Piston(20);
                p3 = new Piston(30);
                p4 = new Piston(40);
            }
        }

        //H4
        class Fastner
        {
            public void CalculateTorque(int radius, int force)
            {
                int torque = radius * force;
                Console.WriteLine($"Torque: {torque}");
            }
        }

        //H5
        class ThermalChamber
        {
            private double temp;
            public double temperature(double temperature)
            {
                temp = temperature;
                return temp;
            }
        }

        // H6
        class Belts
        {
            public void activate()
            {
                Console.WriteLine("Belts activated");
            }
        }

        class RobotArm
        {
            private Belts system;
            public RobotArm(Belts beltsSytm)
            {
                system = beltsSytm;
                system.activate();
            }
        }

        // H7       
        class ActuatorFinder
        {
            public static Actuator FindMaxStroke(Actuator[] actuators)
            {
                // Example logic to find the actuator with the longest stroke
                Actuator longActr = actuators[0]; // Assume the first one is the longest for this example
                foreach (Actuator actr in actuators)
                {
                    if(actr.strokeLength > longActr.strokeLength)
                    {
                        longActr = actr;
                    }
                }
                return longActr;
            }
        }

        // Main method
        static void Main(string[] args)
        {
            // Task 2 - create an instance of Bolt and set threadType
            Bolt M8_Fastener = new Bolt();
            M8_Fastener.threadType = "M8x1.25";

            // Task 4 - create an instance of Bearing and set innerDiameter
            Bearing objBearing1 = new Bearing();
            objBearing1.innerDiameter = 10;
            Bearing objBearing2 = new Bearing();
            objBearing2.innerDiameter = 15;

            // Task 6
            Beam beam = new Beam();
            beam.CalculateLoad();

            // Task M3
            Motor motor = new Motor();
            motor.voltage = 220;
            motor.rpm = 1500;
            Console.WriteLine($"Motor Voltage: {motor.voltage}V, RPM: {motor.rpm}");

            // Task M4
            Chassis chassis = new Chassis();
            chassis.material = "Aluminum";
            Console.WriteLine($"Chassis Material: {chassis.material}");

            // M5
            Pump pump = new Pump();
            pump.StartPump();

            // M6
            Sensor s1 = new Sensor();
            Sensor s2 = new Sensor();
            Sensor s3 = new Sensor();

            Sensor[] sensorArray = { s1, s2, s3 };

            foreach (Sensor sensor in sensorArray)
            {
                sensor.status = "Active";
            }


            // Task M7
            Spring spring = new Spring();

            // H1
            CNC_Machine moveTo = new CNC_Machine();
            moveTo.MoveTo(3, 5);

            // H4
            Fastner fastner = new Fastner();
            Fastner fastner1 = new Fastner();

            fastner.CalculateTorque(5, 10);
            fastner1.CalculateTorque(3, 7);

            // H5
            ThermalChamber chamber = new ThermalChamber();
            double currentTemp = chamber.temperature(25.5);

            // H6            
            Belts beltSystem = new Belts();
            RobotArm robotArm = new RobotArm(beltSystem);

            // H7
            Actuator[] actuators = { new Actuator(10), new Actuator(20), new Actuator(300) };
            Actuator longestActr = ActuatorFinder.FindMaxStroke(actuators);
            Console.WriteLine($"Longest Actuator Stroke: {longestActr.strokeLength}");

            // Task 1 Problem Solving - Sum of load
            ProblemSolving sumationLoad = new ProblemSolving();
            int[] load = { 10, 20, 30, 40 };
            int totalLoad = sumationLoad.FindSum(load);
            Console.WriteLine($"Total Load: {totalLoad}");

            // Task 2 Problem Solving - Fibonacci
            ProblemSolving fibo = new ProblemSolving();
            fibo.Fibonacci(10);

            // Task 3 - Material Resonance Prime Numbers
            ProblemSolving isPrime = new ProblemSolving();
            bool primeResult = isPrime.IsPrime(21);
            Console.WriteLine($"Is 21 a prime number? {primeResult}");

            // Task 4 - Factorial
            ProblemSolving factorial = new ProblemSolving();
            int factResult = factorial.Factorial(5);
            Console.WriteLine($"Factorial of 5: {factResult}");

            // Task 5 - Palindrome Checker
            ProblemSolving palindrome = new ProblemSolving();
            bool palindromeResult = palindrome.IsPalindrome("madam");
            Console.WriteLine($"Is 'madam' a palindrome? {palindromeResult}");
        }
    }
}
