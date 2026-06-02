using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day2
{
    internal class ProblemSolving
    {
        // Task 1 - The load balancer
        public int FindSum(int[] load)
        {
            int sum = 0;

            for (int i = 0; i < load.Length; i++)
            {
                sum = sum + load[i];
            }

            return sum;
        }

        // Task 2 - Fibonacci Sequence
        public void Fibonacci(int n)
        {
            int a = 0, b = 1;

            for (int i = 0; i <= n; i++)
            {
                Console.WriteLine(a);
                int temp = a + b;
                a = b;
                b = temp;
            }
        }

        // Task 3 - Prime Number Checker
        public bool IsPrime(int num)
        {
            if (num <= 1)
            {
                return false;
            }
            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        // Task 4 - Factorial Calculator
        public int Factorial(int n)
        {
            if (n == 0 || n == 1)
            {
                return 1;
            }
            else
            {
                return n * Factorial(n - 1);
            }
        }

        // Task 5 - Palindrome Checker
        public bool IsPalindrome(string str)
        {
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] != str[str.Length - 1 - i])
                {
                    return false;
                }
            }
            return true;
        }

    }
}
