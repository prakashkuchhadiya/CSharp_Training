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

            // H
        }
    }
}
