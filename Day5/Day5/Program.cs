using System;
using System.Linq;

namespace Day5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1 - if statement
            Console.WriteLine("Enter HoleDiameter to Check: ");
            double holeDiameter = Convert.ToDouble(Console.ReadLine());
            if (holeDiameter < 5)
            {
                Console.WriteLine($"HoleDiameter {holeDiameter} is Valid");
            }
            else
            {
                Console.WriteLine($"HoleDiameter {holeDiameter} is Invalid");
            }

            // Task 2 - if else
            Console.WriteLine("Enter Your Weight");
            double weight = Convert.ToDouble(Console.ReadLine());
            if (weight > 100)
            {
                Console.WriteLine($"Entered Weight {weight} is Heavy.");
            }
            else
            {
                Console.WriteLine($"Entered Weight {weight} is Light.");
            }

            // Task 3 - Ternary operator
            Console.WriteLine("Enter your Weight: ");
            double weighted = Convert.ToDouble(Console.ReadLine());
            string result = weighted > 100 ? "Heavy" : "Light";
            Console.WriteLine($"Entered Weight {weighted} is {result}");

            // Task 4 - switch
            Console.WriteLine("Enter Material ID 1 or 2: ");
            int materialID = Convert.ToInt32(Console.ReadLine());
            switch (materialID)
            {
                case 1:
                    Console.WriteLine($"For Material ID {materialID} is Steel");
                    break;
                case 2:
                    Console.WriteLine($"For Material ID {materialID} is Aluminium");
                    break;
                default:
                    Console.WriteLine($"Invalid Material ID {materialID}");
                    break;
            }

            // Task 5 - while loop
            int loop = 1;
            while (loop <= 5)
            {
                Console.WriteLine(loop);
                loop++;
            }
            int reverseLoop = 5;
            while (reverseLoop >= 1)
            {
                Console.WriteLine(reverseLoop);
                reverseLoop--;
            }

            // Task 6 - array of tools3
            string[] tools = { "Extrude", "Revolve", "Sweep" };
            Console.WriteLine($"Selected Second Tool is {tools[1]}");
            Console.WriteLine("All Tools: ");
            foreach (string tool in tools)
            {
                Console.WriteLine(tool);
            }


            // Task 7 - else if

            Console.WriteLine("Enter Temperature: ");
            double temperature = Convert.ToDouble(Console.ReadLine());
            if (temperature < 0)
            {
                Console.WriteLine($"Entered Temperature {temperature} is Freezing");
            }
            else if (temperature >= 0 && temperature < 100)
            {
                Console.WriteLine($"Entered Temperature {temperature} is Normal");
            }
            else
            {
                Console.WriteLine($"Entered Temperature {temperature} is Boiling");
            }

            // Task 8 - do while loop
            int x = 0;
            do
            {
                Console.WriteLine(x);
                x++;
            }
            while (x <= 3);

            // Task 9 - for loop
            Console.WriteLine("Even numbers from 1 to 10: ");
            for (int i = 1; i <= 10; i++)
            {
                if (i % 2 == 0)
                    Console.WriteLine(i);
            }
            Console.WriteLine("Odd numbers from 1 to 10: ");
            for (int i = 1; i <= 10; i++)
            {
                if (i % 2 != 0)
                    Console.WriteLine(i);
            }

            // Task 10 - for loop with inner if statement and break
            for (int i = 1; i <= 10; i++)
            {
                if (i == 7)
                    break;
                Console.WriteLine(i); // This will print numbers from 1 to 6 and then break the loop when it reaches 7
            }


            // Task 11 - loop with continue(skip that condition)
            for (int i = 1; i <= 5; i++)
            {
                if (i == 3)
                    continue;
                Console.WriteLine(i); // This will skip the number 3 and continue with the next iteration
            }

            // Task 12 - int array with for loop
            int[] subjectResult = { 85, 90, 78, 92, 88 };
            for (int i = 0; i < subjectResult.Length; i++)
            {
                Console.WriteLine($"Subject {i + 1} Result: {subjectResult[i]}");
            }

            // Task 13 - sort array
            string[] axis = { "Z", "X", "Y" };
            Array.Sort(axis);
            Console.WriteLine("Sorted Axis: ");
            for (int i = 0; i < axis.Length; i++)
            {

                Console.WriteLine(axis[i]);
            }

            // Task 14 - 2 outer and 4 inner loops
            for (int i = 1; i <= 2; i++)
            {
                for (int j = 1; j <= 4; j++)
                {
                    Console.WriteLine($"({i}, {j})");
                }
            }

            // Task 15 - while loop incrementing 
            int count = 1;
            while (count < 10)
            {
                if (count == 2)
                {
                    count++;
                    continue;
                }

                if (count == 5)
                {
                    break;
                }

                Console.WriteLine(count);
                count++;
            }

            // Task 16 - max min of array
            int[] stresses = { 45, 12, 89, 33 };
            Console.WriteLine($"Max Stress: {stresses.Max()} & Min Stress: {stresses.Min()}");

            // Task 17 - 2D array with 3x3 grid
            int[,] grid =
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Console.Write($"{grid[row, col]} ");
                }
                Console.WriteLine();
            }

            // Task 18 - Printing 2D array
            int resultGrid = grid[2, 1];
            Console.WriteLine($"Value at (2, 1): {resultGrid}");


            // Task 19 - array foreach switch
            int[] ints = { 10, 25, 30, 44, 55 };
            foreach (int i in ints)
            {
                switch (i % 2)
                {
                    case 0:
                        {
                            Console.WriteLine("Pass");
                            break;
                        }
                    case 1:
                        {
                            Console.WriteLine("Fail");
                            break;
                        }
                }
            }
        }
    }
}
