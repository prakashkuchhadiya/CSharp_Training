using Practice.ProblemSolvingQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// Assignment 1
            //Student mark = new Student();
            //mark.Name = "Mark";
            //mark.Marks = 85;
            //Student john = new Student();
            //john.Name = "John";
            //john.Marks = 65;
            //Student tom = new Student();
            //tom.Name = "Tom";
            //tom.Marks = 39;

            //Student[] students = { mark, john, tom };

            //foreach (Student student in students)
            //{
            //    student.Display();
            //    if (student.Marks >= 40)
            //    {
            //        Console.WriteLine($"{student.Name} is PASS");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{student.Name} is FAIL");

            //    }
            //    Console.WriteLine();
            //}

            //// Assignment 2
            //Product[] products = new Product[]
            //{
            //    new Product("Cement", 350, 10),
            //    new Product("Brick", 5, 100),
            //    new Product("Steel", 500, 20)
            //};

            //double totalCost = 0;
            //foreach (Product product in products)
            //{
            //    double productCost = product.Price * product.Quantity;
            //    Console.WriteLine($"Total {product.Name} cost is {productCost} of {product.Quantity}");
            //    totalCost += productCost;
            //}
            //Console.WriteLine($"Total cost of all products is {totalCost}");

            //// Assignment 3
            //Number number = new Number();
            //Console.Write("Enter a number: ");
            //if (number.Value % 2 == 0)
            //{
            //    Console.WriteLine($"{number.Value} is even.");
            //}
            //else
            //{
            //    Console.WriteLine($"{number.Value} is odd.");
            //}

            //// Assignment 4
            //Employee[] employees = new Employee[]
            //{
            //    new Employee("Alice", 30000),
            //    new Employee("Bob", 40000),
            //    new Employee("Charlie", 25000),
            //    new Employee("David", 20000)
            //};

            //foreach(Employee employee in employees)
            //{
            //    if (employee.Salary > 30000)
            //    {
            //        Console.WriteLine($"{employee.Name} Bonus is 5000.");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{employee.Name} Bonus is 2000.");
            //    }
            //}

            //// Assignment 5
            //Rectangle[] rectangles = new Rectangle[]
            //{
            //    new Rectangle(50, 100),
            //    new Rectangle(60, 54),
            //    new Rectangle(12, 10)
            //};

            //foreach (Rectangle rec in rectangles)
            //{
            //    double result = rec.AreaCalculator();
            //    Console.WriteLine($"Aral is {result}");
            //}

            //// Assignment 6
            //Temperature temp1 = new Temperature();
            //temp1.Value = 26;
            //Temperature temp2 = new Temperature();
            //temp2.Value = 43;
            //Temperature temp3 = new Temperature();
            //temp3.Value = 20;

            //Temperature[] temps = {temp1, temp2, temp3 };

            //foreach (Temperature temp in temps)
            //{
            //    if (temp.Value > 30)
            //    {
            //        Console.WriteLine("The Temperature is HOT");
            //    }
            //    else
            //    {
            //        Console.WriteLine("The Temperature is Normal");
            //    }
            //}

            // Find max min sum avrg
            int[] numbers = { 5, 12, 7, 20, 3, 5};
            //int max = ProblemSolvings. FindMax(numbers);
            //Console.WriteLine(max);
            //int min = ProblemSolvings.FindMin(numbers);
            //Console.WriteLine(min);
            //int sumArray = ProblemSolvings.FindSum(numbers);
            //Console.WriteLine(sumArray);

            //double averageArray = ProblemSolvings.FindAvrg(numbers);
            //Console.WriteLine(averageArray);

            //int value = 2;
            //ProblemSolvings.FindValue(numbers, value);
            //ProblemSolvings.ReveresArray(numbers);

            //ProblemSolvings.FindUnique(numbers);

            int[] numbers2 = { 5, 5, 6, 2, 2, 1, 1, 1 };
            //ProblemSolvings.FindFreqcny(numbers2);

            //ProblemSolvings.FindSecLarge(numbers);

            //ProblemSolvings.MergeArray(numbers, numbers2);

            int[] numbers3 = { 1, 3, 4, 5 };
            //int result = ProblemSolvings.FindMissingNum(numbers3);
            //Console.WriteLine(result);

            //// reverse the string
            //string text = "Prakash";
            //ProblemSolvings.ReverseString(text);

            //string text1 = "MadAM";
            //bool palinResult = ProblemSolvings.PalindromeCheck(text1);
            //Console.WriteLine(palinResult);

            string text2 = "eioPrakashhs";
            //int vowelsResult = ProblemSolvings.CountVowels(text2);
            //Console.WriteLine(vowelsResult);

            //ProblemSolvings.DuplicateChar(text2);

            //ProblemSolvings.PrintUnique(text2);

            //ProblemSolvings.NonRepeatedChar(text2);

            int numInt = 1224;
            //int reverseResult = ProblemSolvings.ReverseInteger(numInt);
            //Console.WriteLine(reverseResult);

            int numfact = 5;
            //int resultFact = ProblemSolvings.FactorialCheck(numfact);
            //Console.WriteLine(resultFact);

            //int fiboResult = ProblemSolvings.Fibonacci(15);
            //Console.WriteLine(fiboResult);

            //int sumResult = ProblemSolvings.SumOfNum(numInt);
            //Console.WriteLine(sumResult);

            //int countResult = ProblemSolvings.CountNum(numInt);
            //Console.WriteLine(countResult);

            //string a = "hello";
            //a = "no";
            //int c = 6;
            //c = 7;
            //Console.WriteLine(a);

            RevitElement revitElement = new RevitElement();
            RevitElement wallExt = new Wall();

            revitElement.Draw();
            wallExt.Draw();
            wallExt.Draw(50);
        }
    }
}
