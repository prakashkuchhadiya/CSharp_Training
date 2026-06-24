using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Practice.ProblemSolvingQ
{
    internal class ProblemSolvings
    {
        // find max in array
        public static int FindMax(int[] array)
        {
            int max = array[0];

            foreach (int i in array)
            {
                if (i > max)
                {
                    max = i;
                }
            }
            return max;
        }

        // find min in array
        public static int FindMin(int[] array)
        {
            int min = array[0];

            foreach (int i in array)
            {
                if (i < min)
                {
                    min = i;
                }
            }
            return min;
        }

        // Find sum of array
        public static int FindSum(int[] array)
        {
            int sum = 0;
            foreach (int i in array)
            {
                sum += i;
            }
            return sum;
        }

        // Find the average
        public static double FindAvrg(int[] array)
        {
            double sum = 0;
            for (int i = 0; i < array.Length; i++)
            {
                sum = sum + array[i];
            }
            return sum / array.Length;
        }

        // Find a value in an array
        public static void FindValue(int[] array, int value)
        {
            bool found = false;
            for (int i = 0; i < array.Length; i++)
            {

                if (array[i] == value)
                {
                    Console.WriteLine("Found the Value at index " + i);
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Console.WriteLine("Value not Found");
            }
        }

        // Reverse an array
        public static void ReveresArray(int[] array)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left < right)
            {
                int temp = array[left];
                array[left] = array[right];
                array[right] = temp;
                left++;
                right--;
            }

            foreach (int a in array)
            {
                Console.WriteLine(a);
            }
        }

        // Print unique value
        public static void FindUnique(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                bool isPrinted = false;
                for (int j = 0; j < i; j++)
                {
                    if (array[j] == array[i])
                    {
                        isPrinted = true;
                        break;
                    }
                }
                if (!isPrinted)
                {
                    Console.WriteLine(array[i]);
                }
            }
        }

        // Find Frequency of each element
        public static void FindFreqcny(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                int count = 1;
                bool counted = false;

                for (int k = 0; k < i; k++)
                {
                    if (array[i] == array[k])
                    {
                        counted = true;
                        break;
                    }
                }
                if (counted)
                    continue;
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[i] == array[j])
                    {
                        count++;
                    }
                }
                Console.WriteLine(array[i] + " = " + count);
            }
        }

        // Find second largest
        public static void FindSecLarge(int[] array)
        {
            int large = array[0];
            int secondLarge = array[0];

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > large)
                {
                    secondLarge = large;
                    large = array[i];
                }
                else if (array[i] > secondLarge)
                {
                    secondLarge = array[i];
                }
            }
            Console.WriteLine(secondLarge);
        }

        // merge two array

        public static void MergeArray(int[] array1, int[] array2)
        {
            int[] merged = new int[array1.Length + array2.Length];

            for (int i = 0; i < array1.Length; i++)
            {
                merged[i] = array1[i];
            }

            for (int i = 0; i < array2.Length; i++)
            {
                merged[array1.Length + i] = array2[i];
            }

            foreach (int i in merged)
            {
                Console.WriteLine(i);
            }
        }

        // Find missing numbers 
        public static int FindMissingNum(int[] array)
        {
            int n = array.Length + 1;
            int expectedSum = n * (n + 1) / 2;
            int actualSum = 0;

            foreach (int num in array)
            {
                actualSum = actualSum + num;
            }

            return expectedSum - actualSum;
        }

        // Reverse the string
        public static void ReverseString(string text)
        {
            for (int i = text.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(text[i]);
            }
        }

        // Check Palindrome

        public static bool PalindromeCheck(string text)
        {
            text.ToLower();
            int i = 0, j = text.Length - 1;

            while (i < j)
            {
                if (text[i] != text[j])
                    return false;
                i++;
                j--;
            }
            return true;
        }

        //Count vowels
        public static int CountVowels(string text)
        {
            int count = 0;
            foreach (char c in text)
            {
                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u' ||
                    c == 'A' || c == 'E' || c == 'I' || c == 'O' || c == 'U')
                {
                    count++;
                }
            }
            return count;
        }

        // Find Duplicate Characters
        public static void DuplicateChar(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                for (int j = i + 1; j < text.Length; j++)
                    if (text[i] == text[j])
                    {
                        Console.WriteLine(text[i]);
                        break;
                    }
            }
        }

        //Print Unique Characters Only Once
        public static void PrintUnique(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                bool isUnique = false;
                for (int j = i + 1; j < text.Length; j++)
                {
                    if (text[i] == text[j])
                    {
                        isUnique = true;
                        break;
                    }
                }
                if (!isUnique)
                {
                    Console.WriteLine(text[i]);
                }
            }
        }

        //First Non-Repeated Character
        public static void NonRepeatedChar(string s)
        {
            int count = 1;
            for (int i = 0; i < s.Length; i++)
            {
                for (int j = i + 1; j < s.Length; j++)
                {
                    if (s[i] == s[j])
                    {
                        count++;
                    }
                }
                if (count == 1)
                {
                    Console.WriteLine(s[i]);
                    break;
                }
            }
        }

        // Reverse integer
        public static int ReverseInteger(int num)
        {
            int reverse = 0;
            while (num > 0)
            {
                int digit = num % 10; // num = 1234, digit=4
                reverse = reverse * 10 + digit; // 4
                num = num / 10;
            }
            return reverse;
        }

        // Prime Number
        public static bool IsPrime(int num)
        {
            if (num <= 1) return false;
            if (num == 2 || num == 3) return true;
            if (num % 2 == 0 || num % 3 == 0) return false;
            for (int i = 5; i * i <= num; i = i + 6)
            {
                if (num % i == 0 || num % (i + 2) == 0)
                {
                    return false;
                }
            }
            return true;
        }

        // Factorial
        public static int FactorialCheck(int num)
        {
            if (num < 0) return -1;
            int result = 1;

            for (int i = 2; i <= num; i++)
            {
                result = result * i;
            }
            return result;
        }

        //Fibonacci series
        public static int Fibonacci(int num)
        {
            if (num < 0) return -1;
            if (num == 0) return 0;
            if (num == 1) return 1;

            int prev = 0;
            int curr = 1;

            for (int i = 2; i <= num; ++i)
            {
                int next = prev + curr;
                prev = curr;
                curr = next;
            }
            return curr;
        }

        // Reverse integer palidrome check
        public static bool Palindrome(int num)
        {
            if(num < 0) return false;
            if (num < 10) return true;
            if (num % 10 == 0) return false;

            int original = num;
            int reverse = 0;
            while (num > 0)
            {
                int digit = num % 10; // num = 1234, digit=4
                reverse = reverse * 10 + digit; // 4
                num = num / 10;
            }
            return original == reverse;
        }

        // Sum of numbers
        public static int SumOfNum(int num)
        {
            int sum = 0;
            while(num > 0)
            {
                int digit = num % 10;
                sum += digit;
                num /= 10;
            }
            return sum;
        }

        public static int CountNum(int num)
        {
            int count = 0;
            while(num > 0)
            {
                count++;
                num = num / 10;
            }
            return count;
        }

        // Armstrong num

        

    }
}


