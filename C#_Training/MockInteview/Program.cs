using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MockInteview
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1500, 1200, 1000 };

            int sumNums = numbers.Sum();

            Console.WriteLine("The sum of numbers is :" + sumNums);

            foreach (int i in numbers)
            {
                if (i > 1000)
                {
                    Console.WriteLine(i);
                }
            }

            int count = 3;

            for (int i = numbers.Length-1; i >= 0; i--)
            {
                Console.WriteLine(numbers[i]);
            }
        }
    }
}
